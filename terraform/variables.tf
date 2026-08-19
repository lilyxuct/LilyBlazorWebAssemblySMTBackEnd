variable "name_prefix" {
  description = "Prefix used in resource names."
  type        = string
}

variable "environment" {
  description = "Environment name (dev, test, prod)."
  type        = string
}

variable "location" {
  description = "Azure region for resources."
  type        = string
}

variable "resource_group_name" {
  description = "Resource group name for deployed resources."
  type        = string
}

variable "app_service_sku" {
  description = "SKU for the App Service plan."
  type        = string
  default     = "B1"
}

variable "app_service_always_on" {
  description = "Whether App Service always on is enabled."
  type        = bool
  default     = true
}

variable "aspnetcore_environment" {
  description = "ASPNETCORE_ENVIRONMENT value for the web app."
  type        = string
  default     = "Production"
}

variable "postgresql_admin_username" {
  description = "Admin username for Azure PostgreSQL Flexible Server."
  type        = string
}

variable "postgresql_admin_password" {
  description = "Admin password for Azure PostgreSQL Flexible Server."
  type        = string
  sensitive   = true
}

variable "postgresql_database_name" {
  description = "Azure PostgreSQL database name."
  type        = string
}

variable "postgresql_version" {
  description = "Azure PostgreSQL version."
  type        = string
  default     = "16"
}

variable "postgresql_sku_name" {
  description = "Azure PostgreSQL Flexible Server SKU name."
  type        = string
	default     = "B_Standard_B1ms"
}

variable "postgresql_storage_mb" {
  description = "Storage size in MB for PostgreSQL Flexible Server."
  type        = number
  default     = 32768
}

variable "postgresql_backup_retention_days" {
  description = "Backup retention in days for PostgreSQL Flexible Server."
  type        = number
  default     = 7
}

variable "postgresql_zone" {
  description = "Availability zone for PostgreSQL Flexible Server. Set null to let Azure choose."
  type        = string
  default     = null
}