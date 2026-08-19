name_prefix         = "studentmgmtlilywebassembly"
environment         = "dev"
location            = "centralus"
resource_group_name = "rg-studentmgmt-dev-webassembly"

app_service_sku        = "B1"
app_service_always_on  = true
aspnetcore_environment = "Production"

postgresql_admin_username       = "adminuser"
postgresql_admin_password       = "TestUser2026%"
postgresql_database_name        = "studentmgmtdbwebassembly"
postgresql_version              = "16"
postgresql_sku_name             = "B_Standard_B1ms"
postgresql_storage_mb           = 32768
postgresql_backup_retention_days = 7
postgresql_zone                 = "1"
