#define MyAppName "SAHL"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Ali Sattar"
#define MyAppExeName "SAHL.exe"

[Setup]
AppId={{8A3C4C8B-0D1F-4F8D-9A0F-2D3E7A3B9C11}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
OutputDir=.
OutputBaseFilename=SAHL_Setup
SetupIconFile=SAHL\Resources\appicon.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Dirs]
Name: "{commonappdata}\SAHL"; Permissions: users-modify
Name: "{commonappdata}\SAHL\Database"; Permissions: users-modify

[Files]
Source: "SAHL\bin\Release\SAHL.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "SAHL\bin\Release\SAHL.exe.config"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "SAHL\bin\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "SAHL\bin\Release\*.config"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "SAHL\bin\Release\*.json"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

Source: "SAHL\Database\*.sql"; DestDir: "{commonappdata}\SAHL\Database"; Flags: ignoreversion recursesubdirs createallsubdirs skipifsourcedoesntexist
Source: "AddEntryNumberColumn.sql"; DestDir: "{commonappdata}\SAHL\Database"; Flags: ignoreversion skipifsourcedoesntexist

Source: "SAHL\Resources\icon.ico"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\icon.ico"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; IconFilename: "{app}\icon.ico"

[Run]
; إنشاء Event Source لـ SAHL لتفادي SecurityException
Filename: "powershell.exe"; Parameters: "-ExecutionPolicy Bypass -Command ""New-EventLog -LogName Application -Source 'SAHL' -ErrorAction SilentlyContinue"""; Flags: runhidden
Filename: "{app}\{#MyAppExeName}"; Description: "Run {#MyAppName}"; Flags: nowait postinstall skipifsilent

[Code]
var
  DownloadPage: TDownloadWizardPage;
  FilePage: TWizardPage;
  FilePathEdit: TNewEdit;
  BrowseButton: TNewButton;
  SelectedFilePath: string;

function IsDotNet48Installed(): Boolean;
var
  Release: Cardinal;
begin
  Result := False;
  if RegQueryDWordValue(HKLM,
    'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full',
    'Release', Release) then
  begin
    Result := (Release >= 528040);
  end;
end;

function IsSQLServerInstalled(): Boolean;
var
  Instances: TArrayOfString;
  ServiceState: Cardinal;
begin
  Result := False;

  { 1. الفحص الشامل عبر خدمات ويندوز }
  if RegQueryDWordValue(HKLM, 'SYSTEM\CurrentControlSet\Services\MSSQLSERVER', 'Start', ServiceState) or
     RegQueryDWordValue(HKLM, 'SYSTEM\CurrentControlSet\Services\MSSQL$SQLEXPRESS', 'Start', ServiceState) then
  begin
    Result := True;
    exit;
  end;

  { 2. الفحص في Registry 32-bit و 64-bit }
  if RegGetSubkeyNames(HKLM32, 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', Instances) or
     RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', Instances) then
  begin
    if GetArrayLength(Instances) > 0 then Result := True;
  end;
end;

function InitializeSetup(): Boolean;
begin
  Result := True;

  if not IsDotNet48Installed() then
  begin
    MsgBox(
      '.NET Framework 4.8 is required before installing SAHL.' + #13#10 + #13#10 +
      'Please install .NET Framework 4.8 and then run this setup again.',
      mbCriticalError, MB_OK);
    Result := False;
    exit;
  end;
end;

// ==========================================
// دالة فتح نافذة اختيار الملف OpenFileDialog
// ==========================================
procedure BrowseButtonClick(Sender: TObject);
var
  FileName: string;
begin
  FileName := FilePathEdit.Text;
  // يمكنك تغيير امتدادات الملفات من Filter حسب حاجتك (مثلاً: .bak أو .mdf أو .lic)
  if GetOpenFileName('Select File', FileName, '', 'SQL Backup Files (*.bak)|*.bak|All Files (*.*)|*.*', 'bak') then
  begin
    FilePathEdit.Text := FileName;
    SelectedFilePath := FileName;
  end;
end;

procedure InitializeWizard;
var
  FilePromptLabel: TLabel;
begin
  // 1. إعداد صفحة التحميل
  DownloadPage := CreateDownloadPage(SetupMessage(msgWizardPreparing), SetupMessage(msgPreparingDesc), nil);

  // 2. إنشاء صفحة خاصة لاختيار الملف
  FilePage := CreateCustomPage(wpSelectDir, 'Select Additional File', 'Choose a database backup or license file to include with the installation (Optional).');

  FilePromptLabel := TLabel.Create(FilePage);
  FilePromptLabel.Parent := FilePage.Surface;
  FilePromptLabel.Caption := 'Select file path:';
  FilePromptLabel.Left := 0;
  FilePromptLabel.Top := 10;

  FilePathEdit := TNewEdit.Create(FilePage);
  FilePathEdit.Parent := FilePage.Surface;
  FilePathEdit.Left := 0;
  FilePathEdit.Top := 30;
  FilePathEdit.Width := FilePage.SurfaceWidth - 90;

  BrowseButton := TNewButton.Create(FilePage);
  BrowseButton.Parent := FilePage.Surface;
  BrowseButton.Left := FilePage.SurfaceWidth - 80;
  BrowseButton.Top := 28;
  BrowseButton.Width := 80;
  BrowseButton.Caption := 'Browse...';
  BrowseButton.OnClick := @BrowseButtonClick;
end;

// ==========================================
// نسخ الملف المختار إلى مجلد البرنامج أثناء التثبيت
// ==========================================
procedure CurStepChanged(CurStep: TSetupStep);
var
  DestPath: string;
begin
  if CurStep = ssPostInstall then
  begin
    if (SelectedFilePath <> '') and FileExists(SelectedFilePath) then
    begin
      // نسخ الملف إلى مجلد Database الرئيسي
      DestPath := ExpandConstant('{commonappdata}\SAHL\Database\') + ExtractFileName(SelectedFilePath);
      FileCopy(SelectedFilePath, DestPath, False);
    end;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;

  if CurPageID = wpReady then
  begin
    { التحقق: فقط إذا لم يجد SQL Server يقوم بالتحميل والتثبيت }
    if not IsSQLServerInstalled() then
    begin
      DownloadPage.Clear;
      DownloadPage.Add('https://download.microsoft.com/download/7/c/1/7c14e92e-bdcb-4f89-b7cf-93543e7112d1/SQLEXPR_x64_ENU.exe', 'SQLEXPR_x64_ENU.exe', '');
      DownloadPage.Show;
      try
        try
          DownloadPage.Download;
          DownloadPage.SetText('Installing Microsoft SQL Server 2019 Express...', 'Please wait as SQL Server features are being configured silently in the background. This may take several minutes.');
          
          if not Exec(ExpandConstant('{tmp}\SQLEXPR_x64_ENU.exe'), '/Q /ACTION=Install /FEATURES=SQL /INSTANCENAME=SQLEXPRESS /SQLSVCACCOUNT="NT AUTHORITY\Network Service" /SQLSYSADMINACCOUNTS="BUILTIN\ADMINISTRATORS" /AGTSVCACCOUNT="NT AUTHORITY\Network Service" /IACCEPTSQLSERVERLICENSETERMS /UPDATEENABLED=0', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
          begin
             MsgBox('Failed to automatically install SQL Server Express. Please install it manually. Setup will now abort.', mbError, MB_OK);
             Result := False;
          end;
        except
          if DownloadPage.AbortedByUser then
            MsgBox('SQL Server Express download was aborted. Setup will now exit.', mbInformation, MB_OK)
          else
            MsgBox('Failed to download SQL Server Express. Please verify your internet connection.', mbError, MB_OK);
          
          Result := False;
        end;
      finally
        DownloadPage.Hide;
      end;
    end;
  end;
end;