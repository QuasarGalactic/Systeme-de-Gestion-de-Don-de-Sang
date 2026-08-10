#!/bin/bash

echo "=== Correction namespaces Dashboard DTO ==="

DTO_PATH="Shared/SGDS.Shared/DTOs/Dashboard"

find $DTO_PATH -name "*.cs" -exec sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard;/namespace SGDS.Shared.DTOs.Dashboard.Global;/g' {} \;


sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard.Global;/namespace SGDS.Shared.DTOs.Dashboard.Demande;/g' \
$DTO_PATH/Demande/*.cs


sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard.Global;/namespace SGDS.Shared.DTOs.Dashboard.Donneur;/g' \
$DTO_PATH/Donneur/*.cs


sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard.Global;/namespace SGDS.Shared.DTOs.Dashboard.DonDeSang;/g' \
$DTO_PATH/DonDeSang/*.cs


sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard.Global;/namespace SGDS.Shared.DTOs.Dashboard.Stock;/g' \
$DTO_PATH/Stock/*.cs


sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard.Global;/namespace SGDS.Shared.DTOs.Dashboard.CentrePrelevement;/g' \
$DTO_PATH/CentrePrelevement/*.cs


echo "Namespaces corrigés"
