using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGDS.Server.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CroixRougeHaitienne",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NomSite = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CodeCentre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Departement = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EstActif = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CroixRougeHaitienne", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Partenaire",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TypePartenaire = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Telephone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Adresse = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EstActif = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partenaire", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CentrePrelevement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NomCentrePrelevement = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CodeCentrePrelevement = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Telephone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Adresse = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TypeCentrePrelevement = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EstActif = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CroixRougeHaitienneId = table.Column<Guid>(type: "uuid", nullable: false),
                    PartenaireId = table.Column<Guid>(type: "uuid", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentrePrelevement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CentrePrelevement_CroixRougeHaitienne_CroixRougeHaitienneId",
                        column: x => x.CroixRougeHaitienneId,
                        principalTable: "CroixRougeHaitienne",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CentrePrelevement_Partenaire_PartenaireId",
                        column: x => x.PartenaireId,
                        principalTable: "Partenaire",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Demandeur",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodeDemandeur = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RaisonDemande = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    EstPrioritaire = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    PartenaireId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Demandeur", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Demandeur_Partenaire_PartenaireId",
                        column: x => x.PartenaireId,
                        principalTable: "Partenaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Donneur",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodeDonneur = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GroupeSanguin = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    EstEligible = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    DateDernierDon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PartenaireId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donneur", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Donneur_Partenaire_PartenaireId",
                        column: x => x.PartenaireId,
                        principalTable: "Partenaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Organisation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NomOrganisation = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TypeOrganisation = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Nif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Sigle = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    NomResponsable = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organisation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organisation_Partenaire_Id",
                        column: x => x.Id,
                        principalTable: "Partenaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Personne",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Cin = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Nif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Genre = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    GroupeSanguin = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DateNaissance = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LieuNaissance = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personne", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Personne_Partenaire_Id",
                        column: x => x.Id,
                        principalTable: "Partenaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DonDeSang",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DateDon = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    QuantitePreleveeMl = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Statut = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DonneurId = table.Column<Guid>(type: "uuid", nullable: false),
                    CentrePrelevementId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonDeSang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DonDeSang_CentrePrelevement_CentrePrelevementId",
                        column: x => x.CentrePrelevementId,
                        principalTable: "CentrePrelevement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonDeSang_Donneur_DonneurId",
                        column: x => x.DonneurId,
                        principalTable: "Donneur",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PocheSang",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroPoche = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GroupeSanguin = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Statut = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DonDeSangId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PocheSang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PocheSang_DonDeSang_DonDeSangId",
                        column: x => x.DonDeSangId,
                        principalTable: "DonDeSang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnalyseMedicale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodeAnalyse = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TypeAnalyse = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EstConforme = table.Column<bool>(type: "boolean", nullable: false),
                    DateAnalyse = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Remarques = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PocheSangId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyseMedicale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyseMedicale_PocheSang_PocheSangId",
                        column: x => x.PocheSangId,
                        principalTable: "PocheSang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProduitSanguin",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodeProduit = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TypeProduit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GroupeSanguin = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DatePreparation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateExpiration = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PocheSangId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreePar = table.Column<string>(type: "text", nullable: true),
                    DateDerniereModification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiePar = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProduitSanguin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProduitSanguin_PocheSang_PocheSangId",
                        column: x => x.PocheSangId,
                        principalTable: "PocheSang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyseMedicale_CodeAnalyse",
                table: "AnalyseMedicale",
                column: "CodeAnalyse",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyseMedicale_PocheSangId",
                table: "AnalyseMedicale",
                column: "PocheSangId");

            migrationBuilder.CreateIndex(
                name: "IX_CentrePrelevement_CodeCentrePrelevement",
                table: "CentrePrelevement",
                column: "CodeCentrePrelevement",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CentrePrelevement_CroixRougeHaitienneId",
                table: "CentrePrelevement",
                column: "CroixRougeHaitienneId");

            migrationBuilder.CreateIndex(
                name: "IX_CentrePrelevement_PartenaireId",
                table: "CentrePrelevement",
                column: "PartenaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Demandeur_CodeDemandeur",
                table: "Demandeur",
                column: "CodeDemandeur",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Demandeur_PartenaireId",
                table: "Demandeur",
                column: "PartenaireId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DonDeSang_CentrePrelevementId",
                table: "DonDeSang",
                column: "CentrePrelevementId");

            migrationBuilder.CreateIndex(
                name: "IX_DonDeSang_DonneurId",
                table: "DonDeSang",
                column: "DonneurId");

            migrationBuilder.CreateIndex(
                name: "IX_Donneur_CodeDonneur",
                table: "Donneur",
                column: "CodeDonneur",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Donneur_PartenaireId",
                table: "Donneur",
                column: "PartenaireId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organisation_Nif",
                table: "Organisation",
                column: "Nif");

            migrationBuilder.CreateIndex(
                name: "IX_Personne_Cin",
                table: "Personne",
                column: "Cin");

            migrationBuilder.CreateIndex(
                name: "IX_Personne_Nif",
                table: "Personne",
                column: "Nif");

            migrationBuilder.CreateIndex(
                name: "IX_PocheSang_DonDeSangId",
                table: "PocheSang",
                column: "DonDeSangId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PocheSang_NumeroPoche",
                table: "PocheSang",
                column: "NumeroPoche",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProduitSanguin_CodeProduit",
                table: "ProduitSanguin",
                column: "CodeProduit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProduitSanguin_DateExpiration",
                table: "ProduitSanguin",
                column: "DateExpiration");

            migrationBuilder.CreateIndex(
                name: "IX_ProduitSanguin_PocheSangId",
                table: "ProduitSanguin",
                column: "PocheSangId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyseMedicale");

            migrationBuilder.DropTable(
                name: "Demandeur");

            migrationBuilder.DropTable(
                name: "Organisation");

            migrationBuilder.DropTable(
                name: "Personne");

            migrationBuilder.DropTable(
                name: "ProduitSanguin");

            migrationBuilder.DropTable(
                name: "PocheSang");

            migrationBuilder.DropTable(
                name: "DonDeSang");

            migrationBuilder.DropTable(
                name: "CentrePrelevement");

            migrationBuilder.DropTable(
                name: "Donneur");

            migrationBuilder.DropTable(
                name: "CroixRougeHaitienne");

            migrationBuilder.DropTable(
                name: "Partenaire");
        }
    }
}
