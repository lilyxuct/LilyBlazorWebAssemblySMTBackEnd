# Azure Infrastructure (Terraform)

This folder provisions Azure infrastructure for the .NET 8 Web API:

- Azure Resource Group
- Azure App Service Plan + Linux Web App
- Azure Database for PostgreSQL Flexible Server + Database
- Azure Key Vault (with application connection string secret)

## Prerequisites

- Terraform `>= 1.6`
- Azure CLI authenticated to the target subscription
- A bootstrap Storage Account + Container for Terraform remote state

## 1) Bootstrap remote state (one-time)

Create a resource group, storage account, and container to host Terraform state.

Example:

```powershell
az group create --name rg-tfstate-dev --location eastus
az storage account create --name sttfstatedev001 --resource-group rg-tfstate-dev --location eastus --sku Standard_LRS
az storage container create --name tfstate --account-name sttfstatedev001
```

## 2) Initialize Terraform backend

Use the included `backend.hcl.example` as a template.

```powershell
cd terraform
copy backend.hcl.example backend.hcl
terraform init -backend-config=backend.hcl
```

## 3) Configure environment variables

Copy `terraform.tfvars.example` to `terraform.tfvars` and update values.

```powershell
copy terraform.tfvars.example terraform.tfvars
```

## 4) Plan and apply

```powershell
terraform fmt
terraform validate
terraform plan -out tfplan
terraform apply tfplan
```

## Notes

- The Web App gets `KeyVaultName` and `ConnectionStrings__DefaultConnection` from Key Vault integration.
- PostgreSQL infrastructure matches the current application provider (`UseNpgsql`).
