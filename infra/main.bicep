// Entry point for Reactivities infrastructure.
// Runs at subscription level so it can create the resource group, then deploys the SQL module into it.
//
// Deploy:
//   az deployment sub create -l uksouth -f infra/main.bicep -p adminLogin=... adminObjectId=... clientIpAddress=...
// Delete everything:
//   az group delete -n reactivities-rg

targetScope = 'subscription'

@description('Azure region for the resource group and everything in it.')
param location string = 'uksouth'

@description('Name of the resource group that holds all Reactivities resources.')
param resourceGroupName string = 'reactivities-rg'

@description('Sign-in name of the Entra user who becomes the SQL admin (shown in the portal).')
param adminLogin string

@description('Object ID of that Entra user. Get it with: az ad signed-in-user show --query id -o tsv')
param adminObjectId string

@description('Public IP address of the machine that will connect during development.')
param clientIpAddress string

resource resourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: resourceGroupName
  location: location
}

// A module is another Bicep file. "scope" says which resource group its resources go into.
module sql 'modules/sql.bicep' = {
  name: 'sql'
  scope: resourceGroup
  params: {
    location: location
    adminLogin: adminLogin
    adminObjectId: adminObjectId
    clientIpAddress: clientIpAddress
  }
}

output resourceGroupName string = resourceGroup.name
output sqlServerFqdn string = sql.outputs.sqlServerFqdn
output connectionString string = sql.outputs.connectionString
