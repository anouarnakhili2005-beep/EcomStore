using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomStore.Migrations
{
    /// <inheritdoc />
    public partial class EcommerceV2FullSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Produits_Categorie",
                table: "Produits");

            migrationBuilder.RenameColumn(
                name: "Categorie",
                table: "Produits",
                newName: "Marque");

            migrationBuilder.AddColumn<string>(
                name: "AdresseParDefaut",
                table: "Utilisateurs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                table: "Utilisateurs",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VilleParDefaut",
                table: "Utilisateurs",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Produits",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<int>(
                name: "CategorieId",
                table: "Produits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EstEnVedette",
                table: "Produits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "GarantieMois",
                table: "Produits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ImageGalerie",
                table: "Produits",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PrixAncien",
                table: "Produits",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sku",
                table: "Produits",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Produits",
                type: "nvarchar(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Specifications",
                table: "Produits",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CodePromoId",
                table: "Commandes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodePromoUtilise",
                table: "Commandes",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FraisLivraison",
                table: "Commandes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "NotesClient",
                table: "Commandes",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Remise",
                table: "Commandes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SousTotal",
                table: "Commandes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Avis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<int>(type: "int", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Avis_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Avis_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    Icone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    OrdreAffichage = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CodesPromo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PourcentageRemise = table.Column<int>(type: "int", nullable: false),
                    MontantMinimum = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstActif = table.Column<bool>(type: "bit", nullable: false),
                    DateExpiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NombreUtilisations = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodesPromo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Favoris",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    ProduitId = table.Column<int>(type: "int", nullable: false),
                    DateAjout = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoris", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favoris_Produits_ProduitId",
                        column: x => x.ProduitId,
                        principalTable: "Produits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favoris_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Produits_CategorieId",
                table: "Produits",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_EstEnVedette",
                table: "Produits",
                column: "EstEnVedette");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_Sku",
                table: "Produits",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_CodePromoId",
                table: "Commandes",
                column: "CodePromoId");

            migrationBuilder.CreateIndex(
                name: "IX_Avis_ProduitId",
                table: "Avis",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Avis_UtilisateurId",
                table: "Avis",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Nom",
                table: "Categories",
                column: "Nom",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CodesPromo_Code",
                table: "CodesPromo",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Favoris_ProduitId",
                table: "Favoris",
                column: "ProduitId");

            migrationBuilder.CreateIndex(
                name: "IX_Favoris_UtilisateurId_ProduitId",
                table: "Favoris",
                columns: new[] { "UtilisateurId", "ProduitId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Commandes_CodesPromo_CodePromoId",
                table: "Commandes",
                column: "CodePromoId",
                principalTable: "CodesPromo",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Produits_Categories_CategorieId",
                table: "Produits",
                column: "CategorieId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commandes_CodesPromo_CodePromoId",
                table: "Commandes");

            migrationBuilder.DropForeignKey(
                name: "FK_Produits_Categories_CategorieId",
                table: "Produits");

            migrationBuilder.DropTable(
                name: "Avis");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "CodesPromo");

            migrationBuilder.DropTable(
                name: "Favoris");

            migrationBuilder.DropIndex(
                name: "IX_Produits_CategorieId",
                table: "Produits");

            migrationBuilder.DropIndex(
                name: "IX_Produits_EstEnVedette",
                table: "Produits");

            migrationBuilder.DropIndex(
                name: "IX_Produits_Sku",
                table: "Produits");

            migrationBuilder.DropIndex(
                name: "IX_Commandes_CodePromoId",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "AdresseParDefaut",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "Telephone",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "VilleParDefaut",
                table: "Utilisateurs");

            migrationBuilder.DropColumn(
                name: "CategorieId",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "EstEnVedette",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "GarantieMois",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "ImageGalerie",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "PrixAncien",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "Sku",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "Specifications",
                table: "Produits");

            migrationBuilder.DropColumn(
                name: "CodePromoId",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "CodePromoUtilise",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "FraisLivraison",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "NotesClient",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "Remise",
                table: "Commandes");

            migrationBuilder.DropColumn(
                name: "SousTotal",
                table: "Commandes");

            migrationBuilder.RenameColumn(
                name: "Marque",
                table: "Produits",
                newName: "Categorie");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Produits",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1500)",
                oldMaxLength: 1500);

            migrationBuilder.CreateIndex(
                name: "IX_Produits_Categorie",
                table: "Produits",
                column: "Categorie");
        }
    }
}
