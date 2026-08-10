#!/bin/bash

# ==========================================
# SGDS.Client - Feature Demandes Generator
# ==========================================


CLIENT_PATH="SGDS.Client"

FEATURE_PATH="$CLIENT_PATH/Features/Demandes"


echo "Création de la structure Demandes..."


# Création des dossiers

mkdir -p "$FEATURE_PATH/Pages"
mkdir -p "$FEATURE_PATH/Components"
mkdir -p "$FEATURE_PATH/Services"


# ==========================
# Pages Razor
# ==========================


cat > "$FEATURE_PATH/Pages/Index.razor" <<EOF
@page "/demandes"

<h3>Gestion des demandes de sang</h3>

<p>Liste des demandes</p>

EOF



cat > "$FEATURE_PATH/Pages/Create.razor" <<EOF
@page "/demandes/create"

<h3>Créer une demande de sang</h3>

<DemandeForm />

EOF



cat > "$FEATURE_PATH/Pages/Edit.razor" <<EOF
@page "/demandes/edit/{Id:guid}"

<h3>Modifier une demande</h3>

@code {

    [Parameter]
    public Guid Id { get; set; }

}

EOF



cat > "$FEATURE_PATH/Pages/Details.razor" <<EOF
@page "/demandes/details/{Id:guid}"

<h3>Détails de la demande</h3>


@code {

    [Parameter]
    public Guid Id { get; set; }

}

EOF



# ==========================
# Components
# ==========================


cat > "$FEATURE_PATH/Components/DemandeTable.razor" <<EOF
<MudTable T="DemandeDto">

    <HeaderContent>

        <MudTh>
            Groupe sanguin
        </MudTh>

        <MudTh>
            Quantité
        </MudTh>

    </HeaderContent>


</MudTable>

EOF



cat > "$FEATURE_PATH/Components/DemandeForm.razor" <<EOF
<MudForm>

    <MudTextField 
        Label="Groupe sanguin" />


    <MudNumericField
        Label="Quantité" />


</MudForm>

EOF



# ==========================
# Services
# ==========================


cat > "$FEATURE_PATH/Services/IDemandeService.cs" <<EOF
using SGDS.Shared.DTOs;
using SGDS.Shared.Requests;
using SGDS.Shared.Responses;


namespace SGDS.Client.Features.Demandes.Services;


public interface IDemandeService
{

    Task<ApiResponse<List<DemandeDto>>> GetAllAsync();


    Task<ApiResponse<DemandeDto>> GetByIdAsync(
        Guid id);


    Task<ApiResponse<Guid>> CreateAsync(
        CreateDemandeRequest request);


    Task<ApiResponse<bool>> UpdateAsync(
        Guid id,
        UpdateDemandeRequest request);


    Task<ApiResponse<bool>> DeleteAsync(
        Guid id);

}

EOF



cat > "$FEATURE_PATH/Services/DemandeService.cs" <<EOF
using System.Net.Http.Json;

using SGDS.Shared.DTOs;
using SGDS.Shared.Requests;
using SGDS.Shared.Responses;


namespace SGDS.Client.Features.Demandes.Services;


public class DemandeService : IDemandeService
{

    private readonly HttpClient _http;


    public DemandeService(HttpClient http)
    {
        _http = http;
    }



    public async Task<ApiResponse<List<DemandeDto>>> GetAllAsync()
    {
        return await _http
        .GetFromJsonAsync<ApiResponse<List<DemandeDto>>>(
            "api/demandes")
        ?? new();
    }



    public async Task<ApiResponse<DemandeDto>> GetByIdAsync(Guid id)
    {
        return await _http
        .GetFromJsonAsync<ApiResponse<DemandeDto>>(
            $"api/demandes/{id}")
        ?? new();
    }



    public async Task<ApiResponse<Guid>> CreateAsync(
        CreateDemandeRequest request)
    {

        var response =
        await _http.PostAsJsonAsync(
            "api/demandes",
            request);


        return await response
        .Content
        .ReadFromJsonAsync<ApiResponse<Guid>>()
        ?? new();

    }



    public async Task<ApiResponse<bool>> UpdateAsync(
        Guid id,
        UpdateDemandeRequest request)
    {

        var response =
        await _http.PutAsJsonAsync(
            $"api/demandes/{id}",
            request);


        return await response
        .Content
        .ReadFromJsonAsync<ApiResponse<bool>>()
        ?? new();

    }



    public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {

        var response =
        await _http.DeleteAsync(
            $"api/demandes/{id}");


        return await response
        .Content
        .ReadFromJsonAsync<ApiResponse<bool>>()
        ?? new();

    }

}

EOF


echo "=================================="
echo "Feature Demandes créée avec succès"
echo "=================================="
