; SigortaPro kurulum betiği (Inno Setup 6)
; Derlemek için önce programı yayınlayın, sonra bu dosyayı Inno Setup ile derleyin:
;   dotnet publish SigortaPro.UI -c Release -r win-x64 --self-contained true -o Kurulum/yayin
;   (Kurulum/yayin içindeki appsettings.json'ı silin: içinde API anahtarı olabilir)
;   iscc Kurulum\SigortaPro.iss
; Çıktı: Kurulum\Cikti\SigortaPro_Kurulum.exe

#define UygulamaAdi "SigortaPro"
#define UygulamaSurumu "1.0.0"
#define UygulamaExe "SigortaPro.UI.exe"

[Setup]
AppId={{8C1F4E2A-5B7D-4C3E-9A61-2F0D7B9E4A15}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppVerName={#UygulamaAdi} {#UygulamaSurumu}
AppPublisher=Ahmet Enes ALTUN
AppComments=Yapay Zeka Destekli Sigorta Acentesi Otomasyonu (YMH219 dönem projesi)
; Yönetici izni istemez: program kullanıcının kendi klasörüne kurulur.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#UygulamaAdi}
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
OutputDir=Cikti
OutputBaseFilename=SigortaPro_Kurulum
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#UygulamaExe}
; Setup dosyasının ve sihirbazın simgesi
SetupIconFile=..\SigortaPro.UI\sigortapro.ico

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek seçenekler:"

[Files]
; Yayınlanan programın tüm dosyaları (API anahtarlı appsettings.json hariç)
Source: "yayin\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
; Ayar dosyası örnekten oluşturulur; Gemini anahtarı boş gelir, kullanıcı kendisi yazar.
; Güncelleme kurulumunda kullanıcının girdiği anahtar silinmesin diye mevcut dosyaya dokunulmaz.
Source: "..\SigortaPro.UI\appsettings.example.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#UygulamaExe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#UygulamaExe}"; Description: "SigortaPro'yu şimdi başlat"; Flags: nowait postinstall skipifsilent

[Code]
// Program verileri SQL Server Express LocalDB'de tutar. LocalDB kurulu değilse kullanıcı uyarılır.
function LocalDbKuruluMu(): Boolean;
begin
  Result := RegKeyExists(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions');
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not LocalDbKuruluMu() then
    Result := MsgBox('Bu bilgisayarda SQL Server Express LocalDB bulunamadı.' + #13#10 +
      'SigortaPro verileri LocalDB''de tuttuğu için program LocalDB olmadan açılmaz.' + #13#10#13#10 +
      'LocalDB, Microsoft''un ücretsiz SQL Server Express kurulumunda "LocalDB" seçilerek kurulabilir.' + #13#10#13#10 +
      'Kuruluma yine de devam edilsin mi?', mbConfirmation, MB_YESNO) = IDYES;
end;
