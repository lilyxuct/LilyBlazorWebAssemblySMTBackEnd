output "resource_group_name" {
  description = "Resource group containing the deployed infrastructure."
  value       = azurerm_resource_group.main.name
}

output "web_app_name" {
  description = "Azure Web App name."
  value       = azurerm_linux_web_app.main.name
}

output "web_app_default_hostname" {
  description = "Azure Web App default hostname."
  value       = azurerm_linux_web_app.main.default_hostname
}

output "key_vault_name" {
  description = "Azure Key Vault name."
  value       = azurerm_key_vault.main.name
}

output "postgresql_server_fqdn" {
  description = "Azure PostgreSQL server fully qualified domain name."
  value       = azurerm_postgresql_flexible_server.main.fqdn
}

output "postgresql_database_name" {
  description = "Azure PostgreSQL database name."
  value       = azurerm_postgresql_flexible_server_database.main.name
}