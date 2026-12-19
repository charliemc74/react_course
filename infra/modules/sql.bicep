// Azure SQL for Reactivities: a logical server plus one database on the free offer.
// Called from main.bicep, which creates the resource group and deploys this module into it.

@description('Azure region for every resource. Defaults to the resource group\'s region.')
param location string = resourceGroup().location

@description('Logical SQL server name. Must be unique across all of Azure: lowercase letters, numbers and hyphens.')
param sqlServerName string = 'reactivities-sql-cmcg'

@description('Database name.')
param databaseName string = 'reactivities'

@description('Sign-in name of the Entra user who becomes the SQL admin (shown in the portal).')
param adminLogin string

@description('Object ID of that Entra user. Get it with: az ad signed-in-user show --query id -o tsv')
param adminObjectId string

@description('Public IP address of the machine that will connect during development.')
param clientIpAddress string

// The logical server: a connection endpoint and security boundary, not a VM you manage.
resource sqlServer 'Microsoft.Sql/servers@2023-08-01' = {
  name: sqlServerName
  location: location
  properties: {
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
    // Microsoft Entra only: no SQL username or password exists, so there's nothing to leak.
    administrators: {
      administratorType: 'ActiveDirectory'
      principalType: 'User'
      login: adminLogin
      sid: adminObjectId
      tenantId: subscription().tenantId
      azureADOnlyAuthentication: true
    }
  }
}

// The database, on the free offer: serverless General Purpose with a monthly free allowance.
resource database 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: sqlServer
  name: databaseName
  location: location
  sku: {
    name: 'GP_S_Gen5_2' // GP = General Purpose, S = serverless, Gen5 hardware, max 2 vCores
    tier: 'GeneralPurpose'
    family: 'Gen5'
    capacity: 2
  }
  properties: {
    useFreeLimit: true
    // Pause for the rest of the month when the allowance runs out, instead of billing.
    freeLimitExhaustionBehavior: 'AutoPause'
  }
}

// Lets your laptop connect. Update clientIpAddress and redeploy if your IP changes.
resource clientFirewallRule 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sqlServer
  name: 'AllowClientIp'
  properties: {
    startIpAddress: clientIpAddress
    endIpAddress: clientIpAddress
  }
}

// The special 0.0.0.0 rule means "allow Azure services", so the deployed API can connect later.
resource azureServicesFirewallRule 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sqlServer
  name: 'AllowAllWindowsAzureIps'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

output sqlServerFqdn string = sqlServer.properties.fullyQualifiedDomainName
output connectionString string = 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${databaseName};Authentication=Active Directory Default;Encrypt=True;'
