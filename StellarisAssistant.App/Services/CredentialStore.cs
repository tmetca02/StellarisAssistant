using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using StellarisAssistant.AI;
using StellarisAssistant.Database.Configuration;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Secrets in Windows Credential Manager (generic credentials, for this Windows user), so the database
/// password never sits in a settings file. Visible under Control Panel › Credential Manager ›
/// Windows Credentials as "StellarisAssistant/...".
/// </summary>
public sealed partial class CredentialStore
{
    private const uint GenericCredential = 1;
    private const uint PersistLocalMachine = 2; // survives sign-out, stays on this PC
    private const int ErrorNotFound = 1168;

    /// <summary>
    /// The entry for a database password: per provider, server and user (not per database, since the
    /// server holds the login).
    /// </summary>
    public static string DatabaseTarget(DatabaseOptions options) =>
        $"StellarisAssistant/Database/{options.Provider}/{options.Host.Trim().ToLowerInvariant()}:{options.Port}/{options.Username}";

    /// <summary>
    /// The entry for an AI API key: one per server (scheme, host and port), so the chat and embedding
    /// settings share a key when they point at the same server.
    /// </summary>
    public static string AiTarget(string endpoint) =>
        Uri.TryCreate(endpoint.Trim(), UriKind.Absolute, out var uri)
            ? $"StellarisAssistant/AI/{uri.Scheme}://{uri.Host.ToLowerInvariant()}:{uri.Port}"
            : $"StellarisAssistant/AI/{endpoint.Trim().ToLowerInvariant()}";

    /// <summary>The server the chat key belongs to: the Anthropic API, or the OpenAI-compatible endpoint.</summary>
    public static string AiChatEndpoint(AiProvider provider, string endpoint) =>
        provider == AiProvider.Anthropic ? AiPresets.AnthropicEndpoint : endpoint;

    /// <summary>The stored secret, or null if there's no entry.</summary>
    public string? Read(string target)
    {
        if (!CredRead(target, GenericCredential, 0, out var pointer))
        {
            var error = Marshal.GetLastWin32Error();
            return error == ErrorNotFound ? null : throw new Win32Exception(error);
        }

        try
        {
            var credential = Marshal.PtrToStructure<Credential>(pointer);
            return credential.CredentialBlobSize == 0
                ? string.Empty
                : Marshal.PtrToStringUni(credential.CredentialBlob, (int)credential.CredentialBlobSize / sizeof(char));
        }
        finally
        {
            CredFree(pointer);
        }
    }

    /// <summary>Creates or replaces the entry.</summary>
    public void Write(string target, string userName, string secret)
    {
        var bytes = Encoding.Unicode.GetBytes(secret);
        var blob = Marshal.AllocHGlobal(Math.Max(1, bytes.Length));
        try
        {
            Marshal.Copy(bytes, 0, blob, bytes.Length);
            var credential = new Credential
            {
                Type = GenericCredential,
                TargetName = target,
                UserName = userName,
                CredentialBlob = blob,
                CredentialBlobSize = (uint)bytes.Length,
                Persist = PersistLocalMachine,
            };

            if (!CredWrite(ref credential, 0))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
        }
        finally
        {
            // Don't leave the secret in freed memory.
            Marshal.Copy(new byte[bytes.Length], 0, blob, bytes.Length);
            Marshal.FreeHGlobal(blob);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Credential
    {
        public uint Flags;
        public uint Type;
        public string TargetName;
        public string? Comment;
        public FILETIME LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string? TargetAlias;
        public string? UserName;
    }

    [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredWrite(ref Credential credential, uint flags);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern void CredFree(IntPtr buffer);
}
