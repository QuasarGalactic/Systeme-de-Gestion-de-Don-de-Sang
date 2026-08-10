#!/bin/bash

ROOT="Server"

echo "Correction des namespaces Shared.Common..."

find "$ROOT" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.Common\.Responses/SGDS.Shared.Features.Common.Responses/g' {} +

find "$ROOT" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.Common/SGDS.Shared.Features.Common/g' {} +

echo "Correction terminée."
