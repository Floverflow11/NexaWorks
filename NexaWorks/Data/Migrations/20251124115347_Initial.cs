using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NexaWorks.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OperatingSystems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperatingSystems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Status", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Versions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Versions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductVersion",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    VersionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVersion", x => new { x.ProductId, x.VersionId });
                    table.ForeignKey(
                        name: "FK_ProductVersion_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductVersion_Versions_VersionId",
                        column: x => x.VersionId,
                        principalTable: "Versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    VersionId = table.Column<int>(type: "int", nullable: false),
                    OperatingSystemId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ResolutionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Issue = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    Solution = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_OperatingSystems_OperatingSystemId",
                        column: x => x.OperatingSystemId,
                        principalTable: "OperatingSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Status_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Versions_VersionId",
                        column: x => x.VersionId,
                        principalTable: "Versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VersionOperatingSystem",
                columns: table => new
                {
                    VersionId = table.Column<int>(type: "int", nullable: false),
                    OperatingSystemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionOperatingSystem", x => new { x.VersionId, x.OperatingSystemId });
                    table.ForeignKey(
                        name: "FK_VersionOperatingSystem_OperatingSystems_OperatingSystemId",
                        column: x => x.OperatingSystemId,
                        principalTable: "OperatingSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VersionOperatingSystem_Versions_VersionId",
                        column: x => x.VersionId,
                        principalTable: "Versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "OperatingSystems",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Linux" },
                    { 2, "MacOS" },
                    { 3, "Windows" },
                    { 4, "Android" },
                    { 5, "iOS" },
                    { 6, "Windows Mobile" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Trader en Herbe" },
                    { 2, "Maître des Investissements" },
                    { 3, "Planificateur d’Entraînement" },
                    { 4, "Planificateur d’Anxiété Sociale" }
                });

            migrationBuilder.InsertData(
                table: "Status",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "En Cours" },
                    { 2, "Résolu" }
                });

            migrationBuilder.InsertData(
                table: "Versions",
                columns: new[] { "Id", "Number" },
                values: new object[,]
                {
                    { 1, "1.0" },
                    { 2, "1.1" },
                    { 3, "1.2" },
                    { 4, "1.3" },
                    { 5, "1.0" },
                    { 6, "2.0" },
                    { 7, "2.1" },
                    { 8, "1.0" },
                    { 9, "1.1" },
                    { 10, "2.0" },
                    { 11, "1.0" },
                    { 12, "1.1" }
                });

            migrationBuilder.InsertData(
                table: "ProductVersion",
                columns: new[] { "ProductId", "VersionId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 2, 5 },
                    { 2, 6 },
                    { 2, 7 },
                    { 3, 8 },
                    { 3, 9 },
                    { 3, 10 },
                    { 4, 11 },
                    { 4, 12 }
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "CreationDate", "Issue", "OperatingSystemId", "ProductId", "ResolutionDate", "Solution", "StatusId", "VersionId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2023, 1, 10), "L'application ne se lance pas sur la distribution Ubuntu 20.04. Un message d'erreur concernant une librairie graphique manquante apparaît.", 1, 1, new DateOnly(2023, 1, 12), "Le script d'installation ne vérifiait pas la présence de la dépendance libgtk-3-0. L'utilisateur a installé la librairie manuellement. Le script a été corrigé pour la prochaine mise à jour.", 2, 1 },
                    { 2, new DateOnly(2023, 2, 15), "L'interface utilisateur est tronquée sur les écrans de petite taille. Le bouton \"Vendre\" est inaccessible en mode portrait.", 6, 1, null, null, 1, 3 },
                    { 3, new DateOnly(2023, 3, 3), "Les notifications push concernant les changements de taux d'intérêt arrivent avec un délai de 4 heures.", 5, 2, new DateOnly(2023, 3, 5), "Problème côté serveur identifié. Le fuseau horaire de l'utilisateur n'était pas pris en compte correctement. Correctif appliqué sur le serveur backend.", 2, 5 },
                    { 4, new DateOnly(2023, 3, 20), "La synchronisation des données d'entraînement échoue lorsque le pare-feu Windows Defender est actif.", 3, 3, new DateOnly(2023, 3, 22), "L'utilisateur a dû ajouter une exception manuelle dans le pare-feu. Une note a été ajoutée à la FAQ et l'installateur sera mis à jour pour demander les permissions automatiquement.", 2, 9 },
                    { 5, new DateOnly(2023, 4, 5), "L'application se ferme inopinément lors de l'ouverture du module \"Journal de bord\" sur les appareils Samsung Galaxy S21.", 4, 4, null, null, 1, 11 },
                    { 6, new DateOnly(2023, 5, 12), "Les graphiques boursiers apparaissent flous sur les écrans Retina.", 2, 1, new DateOnly(2023, 5, 15), "Les assets graphiques n'étaient pas optimisés pour la haute résolution. Une mise à jour mineure des icônes et des graphiques a été déployée.", 2, 4 },
                    { 7, new DateOnly(2023, 6, 1), "Impossible de lier un compte bancaire via l'API OpenBanking. Erreur \"Token invalide\".", 4, 2, new DateOnly(2023, 6, 10), "Le certificat de sécurité de l'application avait expiré. Un nouveau certificat a été généré et intégré dans la version 2.1.", 2, 6 },
                    { 8, new DateOnly(2023, 6, 18), "Le chronomètre se décalibrerait de plusieurs secondes après une heure d'utilisation continue sur une machine virtuelle.", 1, 3, null, null, 1, 8 },
                    { 9, new DateOnly(2023, 7, 4), "Le mode sombre ne s'active pas automatiquement selon les réglages du système (iOS 16).", 5, 4, new DateOnly(2023, 7, 5), "Bug identifié dans la détection du thème système. L'utilisateur doit pour l'instant changer le thème manuellement dans les paramètres de l'application en attendant le correctif.", 2, 12 },
                    { 10, new DateOnly(2023, 7, 20), "L'exportation des transactions en format PDF génère un fichier vide de 0 ko.", 3, 1, new DateOnly(2023, 7, 21), "L'utilisateur essayait d'enregistrer le fichier dans un dossier système protégé sans droits d'administrateur. L'utilisateur a changé le dossier de destination vers \"Mes Documents\".", 2, 2 },
                    { 11, new DateOnly(2023, 8, 5), "Lenteur excessive lors du chargement du portefeuille contenant plus de 50 lignes d'investissement. L'application se fige pendant 10 secondes.", 3, 2, null, null, 1, 7 },
                    { 12, new DateOnly(2023, 8, 15), "L'application ne parvient pas à récupérer les données de fréquence cardiaque depuis l'Apple Watch.", 5, 3, new DateOnly(2023, 8, 20), "L'utilisateur avait refusé l'autorisation \"Santé\" lors de la première installation. Guidage de l'utilisateur pour réactiver les permissions dans les réglages d'iOS.", 2, 10 },
                    { 13, new DateOnly(2023, 9, 1), "L'application plante lors de la tentative d'utilisation du GPS pour le suivi de course.", 6, 3, new DateOnly(2023, 9, 2), "Le module GPS était désactivé physiquement sur l'appareil de l'utilisateur pour économiser la batterie. Activation du GPS résout le problème.", 2, 9 },
                    { 14, new DateOnly(2023, 9, 10), "La lecture des fichiers audio de relaxation s'arrête lorsque l'ordinateur passe en mode veille, malgré le réglage \"Lecture en arrière-plan\".", 2, 4, null, null, 1, 12 },
                    { 15, new DateOnly(2023, 9, 25), "Impossible de se connecter avec l'authentification biométrique.", 4, 1, new DateOnly(2023, 9, 28), "Le capteur de l'utilisateur était sale. Après nettoyage et re-scan de l'empreinte dans les paramètres Android, la fonction marche correctement.", 2, 4 },
                    { 16, new DateOnly(2023, 10, 5), "Incompatibilité avec la nouvelle puce M2. L'application utilise une architecture Intel (x86) et Rosetta 2 cause des ralentissements graphiques.", 2, 2, null, null, 1, 7 },
                    { 17, new DateOnly(2023, 10, 15), "Les vidéos de démonstration des exercices n'ont pas de son.", 4, 3, new DateOnly(2023, 10, 16), "Le volume \"Média\" du téléphone était en mode muet, bien que le volume \"Sonnerie\" soit actif. Erreur utilisateur.", 2, 10 },
                    { 18, new DateOnly(2023, 11, 1), "Le clavier virtuel masque le champ de saisie \"Montant\" sur les anciens modèles d'iPhone (SE 2020).", 5, 1, null, null, 1, 3 },
                    { 19, new DateOnly(2023, 11, 12), "Texte illisible (caractères carrés) lors de la saisie de caractères accentués dans le journal.", 3, 4, new DateOnly(2023, 11, 14), "Problème d'encodage de la base de données locale. Un patch a été envoyé à l'utilisateur pour convertir sa base en UTF-8.", 2, 11 },
                    { 20, new DateOnly(2023, 11, 20), "L'application demande de se reconnecter à chaque ouverture, la fonction \"Se souvenir de moi\" ne semble pas fonctionner.", 5, 2, null, null, 1, 6 },
                    { 21, new DateOnly(2023, 12, 1), "Impossible de faire glisser-déposer des exercices personnalisés dans le calendrier.", 2, 3, new DateOnly(2023, 12, 3), "Fonctionnalité non supportée dans la version 1.0. L'utilisateur a été informé que cette fonction a été ajoutée dans la version 1.1 (Mise à jour recommandée).", 2, 8 },
                    { 22, new DateOnly(2023, 12, 10), "L'application demande une mise à jour Java alors que la dernière version est déjà installée.", 2, 1, new DateOnly(2023, 12, 11), "Le chemin d'accès vers Java était incorrect dans les variables d'environnement du Mac de l'utilisateur. Correction manuelle effectuée.", 2, 2 },
                    { 23, new DateOnly(2024, 1, 5), "Consommation excessive de la batterie (30% en 1h) même lorsque l'application est en arrière-plan.", 4, 4, null, null, 1, 12 },
                    { 24, new DateOnly(2024, 1, 15), "Les widgets sur l'écran d'accueil ne se rafraîchissent plus.", 4, 2, new DateOnly(2024, 1, 18), "Le mode \"Économie d'énergie\" d'Android bloquait les données en arrière-plan pour l'application. L'utilisateur a ajouté l'application à la liste blanche.", 2, 7 },
                    { 25, new DateOnly(2024, 1, 20), "Le partage des résultats sur les réseaux sociaux (Instagram Stories) génère une image noire.", 5, 3, null, null, 1, 9 }
                });

            migrationBuilder.InsertData(
                table: "VersionOperatingSystem",
                columns: new[] { "OperatingSystemId", "VersionId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 3, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 2 },
                    { 1, 3 },
                    { 2, 3 },
                    { 3, 3 },
                    { 4, 3 },
                    { 5, 3 },
                    { 6, 3 },
                    { 2, 4 },
                    { 3, 4 },
                    { 4, 4 },
                    { 5, 4 },
                    { 2, 5 },
                    { 5, 5 },
                    { 2, 6 },
                    { 4, 6 },
                    { 5, 6 },
                    { 2, 7 },
                    { 3, 7 },
                    { 4, 7 },
                    { 5, 7 },
                    { 1, 8 },
                    { 2, 8 },
                    { 1, 9 },
                    { 2, 9 },
                    { 3, 9 },
                    { 4, 9 },
                    { 5, 9 },
                    { 6, 9 },
                    { 2, 10 },
                    { 3, 10 },
                    { 4, 10 },
                    { 5, 10 },
                    { 2, 11 },
                    { 3, 11 },
                    { 4, 11 },
                    { 5, 11 },
                    { 2, 12 },
                    { 3, 12 },
                    { 4, 12 },
                    { 5, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductVersion_VersionId",
                table: "ProductVersion",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_OperatingSystemId",
                table: "Tickets",
                column: "OperatingSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ProductId",
                table: "Tickets",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_StatusId",
                table: "Tickets",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_VersionId",
                table: "Tickets",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionOperatingSystem_OperatingSystemId",
                table: "VersionOperatingSystem",
                column: "OperatingSystemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductVersion");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "VersionOperatingSystem");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Status");

            migrationBuilder.DropTable(
                name: "OperatingSystems");

            migrationBuilder.DropTable(
                name: "Versions");
        }
    }
}
