# Deploys infra/main.bicep: the reactivities-rg resource group, the SQL server and the free database.
# Run from anywhere:  .\infra\deploy.ps1
# Rerun it whenever your IP changes. It only updates what has changed.

$ErrorActionPreference = 'Stop'

$expectedSubscription = 'PlayGround Subscription'
$location = 'uksouth'

# 1. Make sure we deploy to the personal subscription, not a work one.
$subscription = az account show --query name -o tsv
if ($subscription -ne $expectedSubscription) {
    Write-Host "Current subscription is '$subscription', expected '$expectedSubscription'." -ForegroundColor Red
    Write-Host "Run: az account set --subscription `"$expectedSubscription`"" -ForegroundColor Yellow
    return
}

# 2. Look up the values Bicep needs, so nothing is hard-coded.
$adminLogin    = az account show --query user.name -o tsv      # shown as the admin's name in the portal
$adminObjectId = az ad signed-in-user show --query id -o tsv   # the admin's ID in Entra
$clientIp      = (Invoke-RestMethod https://api.ipify.org -TimeoutSec 10).Trim()

Write-Host "Subscription : $subscription"
Write-Host "Admin        : $adminLogin ($adminObjectId)"
Write-Host "Your IP      : $clientIp"
Write-Host ""

# 3. Deploy. $PSScriptRoot is the folder this script is in, so the path works from any directory.
az deployment sub create `
    --location $location `
    --template-file "$PSScriptRoot\main.bicep" `
    --parameters adminLogin=$adminLogin adminObjectId=$adminObjectId clientIpAddress=$clientIp `
    --query "{state: properties.provisioningState, outputs: properties.outputs}" `
    --output json
