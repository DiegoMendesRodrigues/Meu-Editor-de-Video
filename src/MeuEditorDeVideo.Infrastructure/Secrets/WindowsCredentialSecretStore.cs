// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.Infrastructure.Secrets;

/// <summary>
/// Cofre do Windows (Credential Manager, via <c>advapi32</c>). A chave fica protegida pelo sistema, atada à conta do usuário
/// (persistência local), e nunca vai para JSON, registro ou logs.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsCredentialSecretStore(string targetPrefix = "MeuEditorDeVideo/IA") : ISecretStore
{
    private const uint CredTypeGeneric = 1;
    private const uint CredPersistLocalMachine = 2;
    private const int ErrorNotFound = 1168;
    private const int MaxBlobBytes = 2560;

    public bool IsAvailable => OperatingSystem.IsWindows();

    public void Save(SecretKey key, string secret)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        var blob = Encoding.UTF8.GetBytes(secret);
        if (blob.Length > MaxBlobBytes) throw new ArgumentException("A chave é maior do que o cofre do Windows aceita.", nameof(secret));
        var handle = GCHandle.Alloc(blob, GCHandleType.Pinned);
        try
        {
            var credential = new Credential
            {
                Type = CredTypeGeneric,
                TargetName = Target(key),
                CredentialBlobSize = (uint)blob.Length,
                CredentialBlob = handle.AddrOfPinnedObject(),
                Persist = CredPersistLocalMachine,
                UserName = key.Account,
            };
            if (!CredWrite(ref credential, 0)) throw new InvalidOperationException("Não foi possível gravar a chave no cofre do Windows.", new Win32Exception());
        }
        finally
        {
            handle.Free();
            Array.Clear(blob);
        }
    }

    public string? Get(SecretKey key)
    {
        if (!CredRead(Target(key), CredTypeGeneric, 0, out var ptr))
        {
            var error = Marshal.GetLastWin32Error();
            if (error == ErrorNotFound) return null;
            throw new InvalidOperationException("Não foi possível ler a chave do cofre do Windows.", new Win32Exception(error));
        }
        try
        {
            var credential = Marshal.PtrToStructure<Credential>(ptr);
            if (credential.CredentialBlobSize == 0 || credential.CredentialBlob == IntPtr.Zero) return null;
            var bytes = new byte[credential.CredentialBlobSize];
            Marshal.Copy(credential.CredentialBlob, bytes, 0, bytes.Length);
            try { return Encoding.UTF8.GetString(bytes); }
            finally { Array.Clear(bytes); }
        }
        finally
        {
            CredFree(ptr);
        }
    }

    public bool Exists(SecretKey key) => Get(key) is not null;

    public void Delete(SecretKey key)
    {
        if (!CredDelete(Target(key), CredTypeGeneric, 0))
        {
            var error = Marshal.GetLastWin32Error();
            if (error != ErrorNotFound) throw new InvalidOperationException("Não foi possível remover a chave do cofre do Windows.", new Win32Exception(error));
        }
    }

    private string Target(SecretKey key) => $"{targetPrefix}/{key.ProviderId}/{key.Account}";

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Credential
    {
        public uint Flags;
        public uint Type;
        public string TargetName;
        public string? Comment;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string? TargetAlias;
        public string? UserName;
    }

    [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool CredWrite(ref Credential credential, uint flags);

    [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool CredDelete(string target, uint type, uint flags);

    [DllImport("advapi32.dll", SetLastError = false)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern void CredFree(IntPtr buffer);
}
