# ========================================
# Script para configurar Google Cloud
# Habilita APIs y crea repositorio Artifact Registry
# ========================================

# Configurar el proyecto
$PROJECT_ID = "flash-adapter-424617-u4"
$REGION = "us-central1"
$REPO_NAME = "cloud-run-source-deploy"

Write-Host "[CONFIG] Configurando Google Cloud para el proyecto: $PROJECT_ID" -ForegroundColor Cyan

# Establecer el proyecto activo
Write-Host "`n[1/3] Configurando proyecto..." -ForegroundColor Yellow
gcloud config set project $PROJECT_ID

# Habilitar APIs necesarias
Write-Host "`n[2/3] Habilitando APIs necesarias..." -ForegroundColor Yellow

Write-Host "  > Cloud Run API..." -ForegroundColor Gray
gcloud services enable run.googleapis.com --project=$PROJECT_ID

Write-Host "  > Artifact Registry API..." -ForegroundColor Gray
gcloud services enable artifactregistry.googleapis.com --project=$PROJECT_ID

Write-Host "  > Cloud Build API..." -ForegroundColor Gray
gcloud services enable cloudbuild.googleapis.com --project=$PROJECT_ID

Write-Host "  > IAM API..." -ForegroundColor Gray
gcloud services enable iam.googleapis.com --project=$PROJECT_ID

Write-Host "  > Container Registry API..." -ForegroundColor Gray
gcloud services enable containerregistry.googleapis.com --project=$PROJECT_ID

# Verificar si el repositorio ya existe
Write-Host "`n[3/3] Verificando repositorio en Artifact Registry..." -ForegroundColor Yellow
$repoExists = gcloud artifacts repositories describe $REPO_NAME --location=$REGION --project=$PROJECT_ID 2>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host "  > Repositorio no existe. Creando..." -ForegroundColor Gray
    gcloud artifacts repositories create $REPO_NAME `
        --repository-format=docker `
        --location=$REGION `
        --description="Repositorio para despliegue en Cloud Run desde GitHub Actions" `
        --project=$PROJECT_ID
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  [OK] Repositorio creado exitosamente!" -ForegroundColor Green
    } else {
        Write-Host "  [ERROR] Error al crear el repositorio" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "  [OK] El repositorio ya existe!" -ForegroundColor Green
}

# Listar APIs habilitadas
Write-Host "`nVerificando APIs habilitadas..." -ForegroundColor Yellow
gcloud services list --enabled --filter="name:(run.googleapis.com OR artifactregistry.googleapis.com OR cloudbuild.googleapis.com)" --project=$PROJECT_ID

# Mostrar información del repositorio
Write-Host "`nInformacion del repositorio:" -ForegroundColor Yellow
gcloud artifacts repositories describe $REPO_NAME --location=$REGION --project=$PROJECT_ID

Write-Host "`n[OK] Configuracion completada!" -ForegroundColor Green
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "Proyecto: $PROJECT_ID" -ForegroundColor White
Write-Host "Region: $REGION" -ForegroundColor White
Write-Host "Repositorio: $REPO_NAME" -ForegroundColor White
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "`nAhora puedes hacer 'git push' y el despliegue sera automatico!" -ForegroundColor Green
