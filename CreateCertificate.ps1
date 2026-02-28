# PowerShell Script to Create a Code Signing Certificate
# For Plexcorp (Pty) Ltd - Ubuntu Shield Application

Write-Host "Creating Code Signing Certificate..." -ForegroundColor Cyan

# Certificate details
$certSubject = "CN=Plexcorp (Pty) Ltd, O=Plexcorp (Pty) Ltd, L=Durban, S=Kwa-Zulu Natal, C=ZA"
$certFriendlyName = "Plexcorp Code Signing Certificate"
$certPassword = "UbuntuShield2024!" # Change this to a secure password

# Create the certificate
$cert = New-SelfSignedCertificate `
    -Type CodeSigningCert `
    -Subject $certSubject `
    -KeyUsage DigitalSignature `
    -FriendlyName $certFriendlyName `
    -CertStoreLocation "Cert:\CurrentUser\My" `
    -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}") `
    -KeyExportPolicy Exportable `
    -NotAfter (Get-Date).AddYears(5)

Write-Host "Certificate created successfully!" -ForegroundColor Green
Write-Host "Thumbprint: $($cert.Thumbprint)" -ForegroundColor Yellow

# Export to PFX file
$pfxPath = Join-Path $PSScriptRoot "PlexcorpCodeSigning.pfx"
$securePassword = ConvertTo-SecureString -String $certPassword -Force -AsPlainText

Export-PfxCertificate `
    -Cert $cert `
    -FilePath $pfxPath `
    -Password $securePassword

Write-Host "Certificate exported to: $pfxPath" -ForegroundColor Green

# Also export public key (CER file) for distribution
$cerPath = Join-Path $PSScriptRoot "PlexcorpCodeSigning.cer"
Export-Certificate -Cert $cert -FilePath $cerPath

Write-Host "Public certificate exported to: $cerPath" -ForegroundColor Green

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Certificate Details:" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Subject: $certSubject"
Write-Host "Thumbprint: $($cert.Thumbprint)"
Write-Host "Valid From: $($cert.NotBefore)"
Write-Host "Valid To: $($cert.NotAfter)"
Write-Host "PFX Password: $certPassword" -ForegroundColor Red
Write-Host "`nIMPORTANT: Store the PFX password securely!" -ForegroundColor Red
Write-Host "========================================`n" -ForegroundColor Cyan

# Display next steps
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. The certificate is installed in your Personal certificate store"
Write-Host "2. Use PlexcorpCodeSigning.pfx for signing your application"
Write-Host "3. Keep the PFX file and password secure"
Write-Host "4. Distribute PlexcorpCodeSigning.cer to users who need to trust your apps"
Write-Host "`nTo use in Visual Studio:"
Write-Host "1. Right-click project -> Properties -> Signing"
Write-Host "2. Check 'Sign the ClickOnce manifests'"
Write-Host "3. Click 'Select from File' and choose PlexcorpCodeSigning.pfx"
Write-Host "4. Enter password: $certPassword" -ForegroundColor Red
