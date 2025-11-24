using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaWorks.Models.Entities;

namespace NexaWorks.Data.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(t => t.Issue).HasMaxLength(3000).IsRequired();
        builder.Property(t => t.Solution).HasMaxLength(3000).IsRequired(false);

        builder.HasOne(t => t.Product)
            .WithMany()
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Version)
            .WithMany()
            .HasForeignKey(t => t.VersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.OperatingSystem)
            .WithMany()
            .HasForeignKey(t => t.OperatingSystemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Status)
            .WithMany()
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Ticket
            {
                Id = 1,
                ProductId = 1, // Trader en Herbe
                VersionId = 1, // 1.0
                OperatingSystemId = 1, // Linux
                CreationDate = new DateOnly(2023, 1, 10),
                ResolutionDate = new DateOnly(2023, 1, 12),
                StatusId = 2, // Résolu
                Issue =
                    "L'application ne se lance pas sur la distribution Ubuntu 20.04. Un message d'erreur concernant une librairie graphique manquante apparaît.",
                Solution =
                    "Le script d'installation ne vérifiait pas la présence de la dépendance libgtk-3-0. L'utilisateur a installé la librairie manuellement. Le script a été corrigé pour la prochaine mise à jour."
            },
            new Ticket
            {
                Id = 2,
                ProductId = 1, // Trader en Herbe
                VersionId = 3, // 1.2
                OperatingSystemId = 6, // Windows Mobile
                CreationDate = new DateOnly(2023, 2, 15),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "L'interface utilisateur est tronquée sur les écrans de petite taille. Le bouton \"Vendre\" est inaccessible en mode portrait.",
                Solution = null
            },
            new Ticket
            {
                Id = 3,
                ProductId = 2, // Maître des Investissements
                VersionId = 5, // 1.0
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2023, 3, 3),
                ResolutionDate = new DateOnly(2023, 3, 5),
                StatusId = 2, // Résolu
                Issue =
                    "Les notifications push concernant les changements de taux d'intérêt arrivent avec un délai de 4 heures.",
                Solution =
                    "Problème côté serveur identifié. Le fuseau horaire de l'utilisateur n'était pas pris en compte correctement. Correctif appliqué sur le serveur backend."
            },
            new Ticket
            {
                Id = 4,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 9, // 1.1
                OperatingSystemId = 3, // Windows
                CreationDate = new DateOnly(2023, 3, 20),
                ResolutionDate = new DateOnly(2023, 3, 22),
                StatusId = 2, // Résolu
                Issue =
                    "La synchronisation des données d'entraînement échoue lorsque le pare-feu Windows Defender est actif.",
                Solution =
                    "L'utilisateur a dû ajouter une exception manuelle dans le pare-feu. Une note a été ajoutée à la FAQ et l'installateur sera mis à jour pour demander les permissions automatiquement."
            },
            new Ticket
            {
                Id = 5,
                ProductId = 4, // Planificateur d’Anxiété Sociale
                VersionId = 11, // 1.0
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2023, 4, 5),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "L'application se ferme inopinément lors de l'ouverture du module \"Journal de bord\" sur les appareils Samsung Galaxy S21.",
                Solution = null
            },
            new Ticket
            {
                Id = 6,
                ProductId = 1, // Trader en Herbe
                VersionId = 4, // 1.3
                OperatingSystemId = 2, // MacOS
                CreationDate = new DateOnly(2023, 5, 12),
                ResolutionDate = new DateOnly(2023, 5, 15),
                StatusId = 2, // Résolu
                Issue = "Les graphiques boursiers apparaissent flous sur les écrans Retina.",
                Solution =
                    "Les assets graphiques n'étaient pas optimisés pour la haute résolution. Une mise à jour mineure des icônes et des graphiques a été déployée."
            },
            new Ticket
            {
                Id = 7,
                ProductId = 2, // Maître des Investissements
                VersionId = 6, // 2.0
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2023, 6, 1),
                ResolutionDate = new DateOnly(2023, 6, 10),
                StatusId = 2, // Résolu
                Issue = "Impossible de lier un compte bancaire via l'API OpenBanking. Erreur \"Token invalide\".",
                Solution =
                    "Le certificat de sécurité de l'application avait expiré. Un nouveau certificat a été généré et intégré dans la version 2.1."
            },
            new Ticket
            {
                Id = 8,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 8, // 1.0
                OperatingSystemId = 1, // Linux
                CreationDate = new DateOnly(2023, 6, 18),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "Le chronomètre se décalibrerait de plusieurs secondes après une heure d'utilisation continue sur une machine virtuelle.",
                Solution = null
            },
            new Ticket
            {
                Id = 9,
                ProductId = 4, // Planificateur d’Anxiété Sociale
                VersionId = 12, // 1.1
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2023, 7, 4),
                ResolutionDate = new DateOnly(2023, 7, 5),
                StatusId = 2, // Résolu
                Issue = "Le mode sombre ne s'active pas automatiquement selon les réglages du système (iOS 16).",
                Solution =
                    "Bug identifié dans la détection du thème système. L'utilisateur doit pour l'instant changer le thème manuellement dans les paramètres de l'application en attendant le correctif."
            },
            new Ticket
            {
                Id = 10,
                ProductId = 1, // Trader en Herbe
                VersionId = 2, // 1.1
                OperatingSystemId = 3, // Windows
                CreationDate = new DateOnly(2023, 7, 20),
                ResolutionDate = new DateOnly(2023, 7, 21),
                StatusId = 2, // Résolu
                Issue = "L'exportation des transactions en format PDF génère un fichier vide de 0 ko.",
                Solution =
                    "L'utilisateur essayait d'enregistrer le fichier dans un dossier système protégé sans droits d'administrateur. L'utilisateur a changé le dossier de destination vers \"Mes Documents\"."
            },
            new Ticket
            {
                Id = 11,
                ProductId = 2, // Maître des Investissements
                VersionId = 7, // 2.1
                OperatingSystemId = 3, // Windows
                CreationDate = new DateOnly(2023, 8, 5),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "Lenteur excessive lors du chargement du portefeuille contenant plus de 50 lignes d'investissement. L'application se fige pendant 10 secondes.",
                Solution = null
            },
            new Ticket
            {
                Id = 12,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 10, // 2.0
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2023, 8, 15),
                ResolutionDate = new DateOnly(2023, 8, 20),
                StatusId = 2, // Résolu
                Issue =
                    "L'application ne parvient pas à récupérer les données de fréquence cardiaque depuis l'Apple Watch.",
                Solution =
                    "L'utilisateur avait refusé l'autorisation \"Santé\" lors de la première installation. Guidage de l'utilisateur pour réactiver les permissions dans les réglages d'iOS."
            },
            new Ticket
            {
                Id = 13,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 9, // 1.1
                OperatingSystemId = 6, // Windows Mobile
                CreationDate = new DateOnly(2023, 9, 1),
                ResolutionDate = new DateOnly(2023, 9, 2),
                StatusId = 2, // Résolu
                Issue = "L'application plante lors de la tentative d'utilisation du GPS pour le suivi de course.",
                Solution =
                    "Le module GPS était désactivé physiquement sur l'appareil de l'utilisateur pour économiser la batterie. Activation du GPS résout le problème."
            },
            new Ticket
            {
                Id = 14,
                ProductId = 4, // Planificateur d’Anxiété Sociale
                VersionId = 12, // 1.1
                OperatingSystemId = 2, // MacOS
                CreationDate = new DateOnly(2023, 9, 10),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "La lecture des fichiers audio de relaxation s'arrête lorsque l'ordinateur passe en mode veille, malgré le réglage \"Lecture en arrière-plan\".",
                Solution = null
            },
            new Ticket
            {
                Id = 15,
                ProductId = 1, // Trader en Herbe
                VersionId = 4, // 1.3
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2023, 9, 25),
                ResolutionDate = new DateOnly(2023, 9, 28),
                StatusId = 2, // Résolu
                Issue = "Impossible de se connecter avec l'authentification biométrique.",
                Solution =
                    "Le capteur de l'utilisateur était sale. Après nettoyage et re-scan de l'empreinte dans les paramètres Android, la fonction marche correctement."
            },
            new Ticket
            {
                Id = 16,
                ProductId = 2, // Maître des Investissements
                VersionId = 7, // 2.1
                OperatingSystemId = 2, // MacOS
                CreationDate = new DateOnly(2023, 10, 5),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "Incompatibilité avec la nouvelle puce M2. L'application utilise une architecture Intel (x86) et Rosetta 2 cause des ralentissements graphiques.",
                Solution = null
            },
            new Ticket
            {
                Id = 17,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 10, // 2.0
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2023, 10, 15),
                ResolutionDate = new DateOnly(2023, 10, 16),
                StatusId = 2, // Résolu
                Issue = "Les vidéos de démonstration des exercices n'ont pas de son.",
                Solution =
                    "Le volume \"Média\" du téléphone était en mode muet, bien que le volume \"Sonnerie\" soit actif. Erreur utilisateur."
            },
            new Ticket
            {
                Id = 18,
                ProductId = 1, // Trader en Herbe
                VersionId = 3, // 1.2
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2023, 11, 1),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "Le clavier virtuel masque le champ de saisie \"Montant\" sur les anciens modèles d'iPhone (SE 2020).",
                Solution = null
            },
            new Ticket
            {
                Id = 19,
                ProductId = 4, // Planificateur d’Anxiété Sociale
                VersionId = 11, // 1.0
                OperatingSystemId = 3, // Windows
                CreationDate = new DateOnly(2023, 11, 12),
                ResolutionDate = new DateOnly(2023, 11, 14),
                StatusId = 2, // Résolu
                Issue =
                    "Texte illisible (caractères carrés) lors de la saisie de caractères accentués dans le journal.",
                Solution =
                    "Problème d'encodage de la base de données locale. Un patch a été envoyé à l'utilisateur pour convertir sa base en UTF-8."
            },
            new Ticket
            {
                Id = 20,
                ProductId = 2, // Maître des Investissements
                VersionId = 6, // 2.0
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2023, 11, 20),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "L'application demande de se reconnecter à chaque ouverture, la fonction \"Se souvenir de moi\" ne semble pas fonctionner.",
                Solution = null
            },
            new Ticket
            {
                Id = 21,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 8, // 1.0
                OperatingSystemId = 2, // MacOS
                CreationDate = new DateOnly(2023, 12, 1),
                ResolutionDate = new DateOnly(2023, 12, 3),
                StatusId = 2, // Résolu
                Issue =
                    "Impossible de faire glisser-déposer des exercices personnalisés dans le calendrier.",
                Solution =
                    "Fonctionnalité non supportée dans la version 1.0. L'utilisateur a été informé que cette fonction a été ajoutée dans la version 1.1 (Mise à jour recommandée)."
            },
            new Ticket
            {
                Id = 22,
                ProductId = 1, // Trader en Herbe
                VersionId = 2, // 1.1
                OperatingSystemId = 2, // MacOS
                CreationDate = new DateOnly(2023, 12, 10),
                ResolutionDate = new DateOnly(2023, 12, 11),
                StatusId = 2, // Résolu
                Issue = "L'application demande une mise à jour Java alors que la dernière version est déjà installée.",
                Solution =
                    "Le chemin d'accès vers Java était incorrect dans les variables d'environnement du Mac de l'utilisateur. Correction manuelle effectuée."
            },
            new Ticket
            {
                Id = 23,
                ProductId = 4, // Planificateur d’Anxiété Sociale
                VersionId = 12, // 1.1
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2024, 1, 5),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue =
                    "Consommation excessive de la batterie (30% en 1h) même lorsque l'application est en arrière-plan.",
                Solution = null
            },
            new Ticket
            {
                Id = 24,
                ProductId = 2, // Maître des Investissements
                VersionId = 7, // 2.1
                OperatingSystemId = 4, // Android
                CreationDate = new DateOnly(2024, 1, 15),
                ResolutionDate = new DateOnly(2024, 1, 18),
                StatusId = 2, // Résolu
                Issue = "Les widgets sur l'écran d'accueil ne se rafraîchissent plus.",
                Solution =
                    "Le mode \"Économie d'énergie\" d'Android bloquait les données en arrière-plan pour l'application. L'utilisateur a ajouté l'application à la liste blanche."
            },
            new Ticket
            {
                Id = 25,
                ProductId = 3, // Planificateur d’Entraînement
                VersionId = 9, // 1.1
                OperatingSystemId = 5, // iOS
                CreationDate = new DateOnly(2024, 1, 20),
                ResolutionDate = null,
                StatusId = 1, // En cours
                Issue = "Le partage des résultats sur les réseaux sociaux (Instagram Stories) génère une image noire.",
                Solution = null
            }
        );
    }
}