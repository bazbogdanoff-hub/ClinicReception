# Те саме, що перевіряє конвеєр: формат, складання, тести й поріг покриття.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build -c Release --no-restore -warnaserror
dotnet test -c Release --no-build `
    -p:CollectCoverage=true `
    -p:CoverletOutputFormat=cobertura `
    '-p:Include=[ClinicReception.Core]*' `
    '-p:Exclude=[ClinicReception.Core]ClinicReception.Core.Infrastructure.*' `
    -p:Threshold=70 `
    -p:ThresholdType=line
