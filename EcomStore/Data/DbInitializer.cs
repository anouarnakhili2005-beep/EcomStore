using EcomStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Data;

/// <summary>
/// Applique les migrations EF Core et initialise un catalogue e-commerce riche et réaliste (6 catégories, 16 produits, 3 codes promo, 8 commandes, 12 avis).
/// </summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        context.Database.Migrate();

        var hasher = new PasswordHasher<Utilisateur>();

        // 1. Utilisateurs (1 Admin + 3 Clients marocains réalistes)
        if (!context.Utilisateurs.Any())
        {
            var admin = new Utilisateur
            {
                Nom = "Admin Principal",
                Email = "admin@store.ma",
                Role = "Admin",
                Telephone = "0522481020",
                AdresseParDefaut = "Technopark Casablanca, Route de Nouaceur",
                VilleParDefaut = "Casablanca",
                DateCreation = DateTime.UtcNow.AddDays(-45)
            };
            admin.MotDePasseHash = hasher.HashPassword(admin, "Admin123");

            var anouar = new Utilisateur
            {
                Nom = "Anouar Benali",
                Email = "client@store.ma",
                Role = "Client",
                Telephone = "0661248910",
                AdresseParDefaut = "42 Boulevard d'Anfa, Appt 8",
                VilleParDefaut = "Casablanca",
                DateCreation = DateTime.UtcNow.AddDays(-24)
            };
            anouar.MotDePasseHash = hasher.HashPassword(anouar, "Client123");

            var salma = new Utilisateur
            {
                Nom = "Salma Bennani",
                Email = "salma.bennani@store.ma",
                Role = "Client",
                Telephone = "0662391405",
                AdresseParDefaut = "18 Avenue Fal Ould Oumeir, Agdal",
                VilleParDefaut = "Rabat",
                DateCreation = DateTime.UtcNow.AddDays(-18)
            };
            salma.MotDePasseHash = hasher.HashPassword(salma, "Client123");

            var youssef = new Utilisateur
            {
                Nom = "Youssef El Alami",
                Email = "youssef.alami@store.ma",
                Role = "Client",
                Telephone = "0670451298",
                AdresseParDefaut = "Résidence Les Palmiers, Bd Mohammed VI",
                VilleParDefaut = "Tanger",
                DateCreation = DateTime.UtcNow.AddDays(-11)
            };
            youssef.MotDePasseHash = hasher.HashPassword(youssef, "Client123");

            context.Utilisateurs.AddRange(admin, anouar, salma, youssef);
            context.SaveChanges();
        }

        // 2. Catégories (6 catégories structurées)
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Categorie { Nom = "Périphériques", Slug = "peripheriques", Description = "Claviers mécaniques, souris haute précision et contrôleurs bureau.", Icone = "keyboard", OrdreAffichage = 1 },
                new Categorie { Nom = "Audio", Slug = "audio", Description = "Casques studio ANC, microphones broadcast et écouteurs Hi-Res.", Icone = "headphones", OrdreAffichage = 2 },
                new Categorie { Nom = "Écrans", Slug = "ecrans", Description = "Moniteurs IPS 165Hz, dalles 4K créatives et ultrawide incurvés.", Icone = "monitor", OrdreAffichage = 3 },
                new Categorie { Nom = "Stockage", Slug = "stockage", Description = "SSD NVMe Gen4 ultra-rapides et disques externes antichoc.", Icone = "hard-drive", OrdreAffichage = 4 },
                new Categorie { Nom = "Composants", Slug = "composants", Description = "Mémoire DDR5, cartes graphiques, alimentations modulaires et refroidissement.", Icone = "cpu", OrdreAffichage = 5 },
                new Categorie { Nom = "Accessoires", Slug = "accessoires", Description = "Stations d'accueil USB-C 100W, webcams 4K et chargeurs GaN.", Icone = "cable", OrdreAffichage = 6 }
            );
            context.SaveChanges();
        }

        var catMap = context.Categories.ToDictionary(c => c.Slug, c => c.Id);

        // 3. Catalogue Produits (16 produits complets avec marques, SKU, specs, promos)
        if (!context.Produits.Any())
        {
            var produits = new List<Produit>
            {
                new()
                {
                    Sku = "TS-KB-101",
                    Nom = "Clavier Mécanique Keychron K2 Pro",
                    Slug = "clavier-mecanique-keychron-k2-pro",
                    Marque = "Keychron",
                    CategorieId = catMap["peripheriques"],
                    Description = "Clavier mécanique sans fil 75 % programmable QMK/VIA avec châssis aluminium, switchs linéaires pré-lubrifiés et double mode Bluetooth 5.1 / USB-C.",
                    Specifications = "Format: 75 % compact (84 touches)\nSwitchs: Keychron K Pro Red linéaires (Hot-Swappable)\nConnectivité: Bluetooth 5.1 (3 appareils) & USB-C\nBatterie: 4 000 mAh (jusqu'à 100 h)\nCompatibilité: Windows, macOS et Linux",
                    Prix = 890,
                    PrixAncien = 1090,
                    Stock = 14,
                    EstEnVedette = true,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1595225476474-87563907a212?w=800&q=80",
                    ImageGalerie = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=800&q=80;https://images.unsplash.com/photo-1618384887929-16ec33fab9ef?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-20)
                },
                new()
                {
                    Sku = "TS-MS-102",
                    Nom = "Souris Sans Fil Logitech Pro X Superlight",
                    Slug = "souris-logitech-pro-x-superlight",
                    Marque = "Logitech",
                    CategorieId = catMap["peripheriques"],
                    Description = "Conçue pour la précision absolue : poids plume de 63 g, capteur HERO 25K sans lissage et technologie sans fil LIGHTSPEED à latence 1 ms.",
                    Specifications = "Capteur: HERO 25 600 DPI\nPoids: 63 g ultra-léger\nAutonomie: 70 heures en utilisation continue\nConnectivité: Dongle USB LIGHTSPEED 2.4 GHz\nPatins: PTFE pur sans additif",
                    Prix = 1190,
                    PrixAncien = 1390,
                    Stock = 18,
                    EstEnVedette = true,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?w=800&q=80",
                    ImageGalerie = "https://images.unsplash.com/photo-1615663245857-ac93bb7c39e7?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-18)
                },
                new()
                {
                    Sku = "TS-KB-103",
                    Nom = "Souris Ergonomique MX Master 3S",
                    Slug = "souris-logitech-mx-master-3s",
                    Marque = "Logitech",
                    CategorieId = catMap["peripheriques"],
                    Description = "La référence productivité : molette électromagnétique MagSpeed silencieuse (1 000 lignes/sec), capteur 8 000 DPI fonctionnant même sur verre et multi-postes Flow.",
                    Specifications = "Capteur: Darkfield 8 000 DPI (compatible verre)\nBoutons: 7 boutons programmables silencieux\nMolette: MagSpeed acier usiné + molette pouce\nAutonomie: Jusqu'à 70 jours (USB-C charge rapide)\nMulti-appareils: Jusqu'à 3 PC/Mac",
                    Prix = 980,
                    Stock = 11,
                    EstEnVedette = false,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1615663245857-ac93bb7c39e7?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-9)
                },
                new()
                {
                    Sku = "TS-AU-201",
                    Nom = "Casque Studio Sony WH-1000XM5 ANC",
                    Slug = "casque-sony-wh-1000xm5-anc",
                    Marque = "Sony",
                    CategorieId = catMap["audio"],
                    Description = "Réduction de bruit active de référence grâce à 8 microphones et deux processeurs dédiés. Audio Hi-Res LDAC, confort ultra-léger et 30 h d'autonomie.",
                    Specifications = "Réduction de bruit: Active hybride (8 micros)\nTransducteurs: 30 mm en fibre de carbone\nCodecs audio: LDAC, AAC, SBC\nAutonomie: 30 h (ANC actif) / 3 min charge = 3 h\nConnexion: Bluetooth 5.2 Multipoint + Jack 3.5 mm",
                    Prix = 2890,
                    PrixAncien = 3490,
                    Stock = 7,
                    EstEnVedette = true,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&q=80",
                    ImageGalerie = "https://images.unsplash.com/photo-1583394838336-acd977736f90?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-17)
                },
                new()
                {
                    Sku = "TS-AU-202",
                    Nom = "Microphone USB-C Rode NT-USB+",
                    Slug = "microphone-rode-nt-usb-plus",
                    Marque = "Rode",
                    CategorieId = catMap["audio"],
                    Description = "Microphone à condensateur studio avec préampli Revolution intégré, traitement DSP APHEX matériel et sortie casque monitoring sans latence.",
                    Specifications = "Directivité: Cardioïde studio\nRésolution: 24-bit / 48 kHz\nConnectique: USB-C plug-and-play (PC, Mac, mobile)\nAccessoires inclus: Filtre anti-pop + trépied bureau\nMonitoring: Sortie casque 3.5 mm latence zéro",
                    Prix = 1490,
                    Stock = 9,
                    EstEnVedette = false,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1590602847861-f357a9332bbc?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-12)
                },
                new()
                {
                    Sku = "TS-AU-203",
                    Nom = "Casque Gaming HyperX Cloud III Wireless",
                    Slug = "casque-hyperx-cloud-iii-wireless",
                    Marque = "HyperX",
                    CategorieId = catMap["audio"],
                    Description = "Jusqu'à 120 heures d'autonomie, haut-parleurs inclinés 53 mm DTS Headphone:X Spatial Audio et arceau aluminium ultra-résistant.",
                    Specifications = "Autonomie: Jusqu'à 120 heures\nHaut-parleurs: 53 mm inclinés néodyme\nAudio spatial: DTS Headphone:X\nMicro: 10 mm détachable avec LED mute\nCompatibilité: PC, PS5, Nintendo Switch",
                    Prix = 1240,
                    PrixAncien = 1450,
                    Stock = 12,
                    EstEnVedette = false,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1583394838336-acd977736f90?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-6)
                },
                new()
                {
                    Sku = "TS-MN-301",
                    Nom = "Écran LG UltraGear 27\" QHD 165Hz Nano IPS",
                    Slug = "ecran-lg-ultragear-27-qhd-165hz",
                    Marque = "LG",
                    CategorieId = catMap["ecrans"],
                    Description = "Dalle Nano IPS 2560×1440 calibrée 98 % DCI-P3, temps de réponse 1 ms GtG, compatible NVIDIA G-Sync & AMD FreeSync Premium avec pied réglable.",
                    Specifications = "Diagonale: 27 pouces (68,5 cm)\nRésolution: QHD 2560 × 1440 pixels\nFréquence: 165 Hz (1 ms GtG)\nColorimétrie: 98 % DCI-P3, HDR10\nConnectique: 2× HDMI 2.0, 1× DisplayPort 1.4, Hub USB",
                    Prix = 2690,
                    PrixAncien = 3150,
                    Stock = 4,
                    EstEnVedette = true,
                    GarantieMois = 36,
                    ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=800&q=80",
                    ImageGalerie = "https://images.unsplash.com/photo-1585792180666-f7347c490ee2?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-15)
                },
                new()
                {
                    Sku = "TS-MN-302",
                    Nom = "Écran Ultrawide 34\" WQHD Incurvé ASUS ProArt",
                    Slug = "ecran-ultrawide-34-wqhd-asus",
                    Marque = "ASUS",
                    CategorieId = catMap["ecrans"],
                    Description = "Format panoramique 21:9 idéal pour le développement, le montage vidéo et le multitâche intensif. Calibré Delta E < 2 en usine avec station USB-C 90 W intégrée.",
                    Specifications = "Diagonale: 34 pouces incurvé 1500R (21:9)\nRésolution: WQHD 3440 × 1440 pixels\nFréquence: 144 Hz Adaptive-Sync\nUSB-C: Power Delivery 90 W + Switch KVM intégré\nPrécision couleur: 100 % sRGB, Delta E < 2",
                    Prix = 4590,
                    PrixAncien = 5190,
                    Stock = 2,
                    EstEnVedette = true,
                    GarantieMois = 36,
                    ImageUrl = "https://images.unsplash.com/photo-1585792180666-f7347c490ee2?w=800&q=80",
                    ImageGalerie = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-4)
                },
                new()
                {
                    Sku = "TS-ST-401",
                    Nom = "SSD Samsung 990 PRO NVMe Gen4 1 To",
                    Slug = "ssd-samsung-990-pro-1to",
                    Marque = "Samsung",
                    CategorieId = catMap["stockage"],
                    Description = "Performances PCIe 4.0 de pointe jusqu'à 7 450 Mo/s en lecture séquentielle, efficacité énergétique accrue de 50 % et contrôle thermique nickelé.",
                    Specifications = "Capacité: 1 To (M.2 2280)\nInterface: PCIe Gen 4.0 x4, NVMe 2.0\nLecture séquentielle: Jusqu'à 7 450 Mo/s\nÉcriture séquentielle: Jusqu'à 6 900 Mo/s\nEndurance: 600 TBW",
                    Prix = 1090,
                    Stock = 16,
                    EstEnVedette = true,
                    GarantieMois = 60,
                    ImageUrl = "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-11)
                },
                new()
                {
                    Sku = "TS-ST-402",
                    Nom = "SSD Externe SanDisk Extreme Pro 2 To",
                    Slug = "ssd-externe-sandisk-extreme-pro-2to",
                    Marque = "SanDisk",
                    CategorieId = catMap["stockage"],
                    Description = "Châssis aluminium forgé certifié IP65 résistant à l'eau et la poussière, transferts USB 3.2 Gen 2x2 à 2 000 Mo/s et chiffrement matériel AES 256 bits.",
                    Specifications = "Capacité: 2 To\nDébit max: 2 000 Mo/s lecture & écriture\nProtection: IP65 + résistance chutes 3 m\nSécurité: Chiffrement matériel AES 256 bits\nCâbles inclus: USB-C vers USB-C & USB-C vers USB-A",
                    Prix = 1950,
                    PrixAncien = 2290,
                    Stock = 3,
                    EstEnVedette = false,
                    GarantieMois = 36,
                    ImageUrl = "https://images.unsplash.com/photo-1531492746076-161ca9bcad58?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-8)
                },
                new()
                {
                    Sku = "TS-CP-501",
                    Nom = "Kit RAM Corsair Vengeance DDR5 32 Go (2×16)",
                    Slug = "ram-corsair-vengeance-ddr5-32go",
                    Marque = "Corsair",
                    CategorieId = catMap["composants"],
                    Description = "Fréquence 6000 MHz CL30 optimisée Intel XMP 3.0 & AMD EXPO, dissipateur aluminium massif profil bas compatible avec tous les ventirads.",
                    Specifications = "Capacité: 32 Go (2 × 16 Go)\nFréquence: 6 000 MT/s (PC5-48000)\nLatence: CL30-36-36-76\nProfils: Intel XMP 3.0 & AMD EXPO\nTension: 1.40 V avec régulation PMIC intégrée",
                    Prix = 1320,
                    Stock = 13,
                    EstEnVedette = true,
                    GarantieMois = 36,
                    ImageUrl = "https://images.unsplash.com/photo-1562976540-1502c2145186?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-5)
                },
                new()
                {
                    Sku = "TS-CP-502",
                    Nom = "Alimentation Corsair RM850e 850W 80+ Gold",
                    Slug = "alimentation-corsair-rm850e-850w",
                    Marque = "Corsair",
                    CategorieId = catMap["composants"],
                    Description = "Alimentation entièrement modulaire certifiée ATX 3.0 & PCIe 5.0 avec câble 12VHPWR natif et mode ventilateur Zero RPM silencieux.",
                    Specifications = "Puissance: 850 W continus\nRendement: 80 PLUS Gold (>90 %)\nNorme: ATX 3.0 / PCIe 5.0 (câble 12VHPWR inclus)\nCâblage: 100 % modulaire\nVentilateur: 120 mm Rifle Bearing mode Zero RPM",
                    Prix = 1280,
                    Stock = 8,
                    EstEnVedette = false,
                    GarantieMois = 36,
                    ImageUrl = "https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-3)
                },
                new()
                {
                    Sku = "TS-CP-503",
                    Nom = "Carte Graphique MSI GeForce RTX 4060 Ti 8 Go",
                    Slug = "carte-graphique-msi-rtx-4060-ti",
                    Marque = "MSI",
                    CategorieId = catMap["composants"],
                    Description = "Architecture NVIDIA Ada Lovelace avec DLSS 3, Ray Tracing 3e génération et double ventilateur TORX 4.0 ultra-silencieux pour gaming 1440p et création IA.",
                    Specifications = "GPU: NVIDIA GeForce RTX 4060 Ti\nMémoire: 8 Go GDDR6 (128-bit)\nRefroidissement: Double ventilateur TORX 4.0\nSorties vidéo: 3× DisplayPort 1.4a, 1× HDMI 2.1a\nConsommation: 160 W (alim 550 W recommandée)",
                    Prix = 4490,
                    Stock = 4,
                    EstEnVedette = true,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1591488320449-011701bb6704?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-2)
                },
                new()
                {
                    Sku = "TS-AC-601",
                    Nom = "Dock Station Anker 575 USB-C 13-en-1",
                    Slug = "dock-station-anker-575-usb-c",
                    Marque = "Anker",
                    CategorieId = catMap["accessoires"],
                    Description = "Transformez votre PC portable en véritable station de travail : triple affichage HDMI/DisplayPort, Ethernet Gigabit, charge 85 W et lecteur SD/microSD.",
                    Specifications = "Ports vidéo: 2× HDMI 4K + 1× DisplayPort\nCharge hôte: USB-C Power Delivery 85 W\nRéseau: Ethernet RJ45 1 Gbps\nUSB: 3× USB-A 5 Gbps + 1× USB-C 10 Gbps\nAdaptateur secteur: 135 W inclus",
                    Prix = 1150,
                    Stock = 15,
                    EstEnVedette = false,
                    GarantieMois = 18,
                    ImageUrl = "https://images.unsplash.com/photo-1625842268584-8f3296236761?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-14)
                },
                new()
                {
                    Sku = "TS-AC-602",
                    Nom = "Webcam 4K Elgato Facecam Pro",
                    Slug = "webcam-4k-elgato-facecam-pro",
                    Marque = "Elgato",
                    CategorieId = catMap["accessoires"],
                    Description = "Première webcam 4K60 réelle avec capteur Sony STARVIS grand format, objectif autofocus studio f/2.0 et réglages manuels ISO/exposition via Camera Hub.",
                    Specifications = "Résolution: 4K 2160p à 60 images/sec\nCapteur: Sony STARVIS CMOS 1/1.8\"\nOptique: Verre 8 éléments f/2.0, champ 90°\nInterface: USB-C 3.0\nFixation: Pince écran + pas de vis trépied 1/4\"",
                    Prix = 2190,
                    PrixAncien = 2490,
                    Stock = 6,
                    EstEnVedette = false,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1587826080692-f439cd0b70da?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-7)
                },
                new()
                {
                    Sku = "TS-AC-603",
                    Nom = "Chargeur GaN Anker Prime 100W 3 Ports",
                    Slug = "chargeur-gan-anker-prime-100w",
                    Marque = "Anker",
                    CategorieId = catMap["accessoires"],
                    Description = "Format ultra-compact GaN II capable d'alimenter simultanément un MacBook Pro, une tablette et un smartphone avec protection thermique ActiveShield 2.0.",
                    Specifications = "Puissance totale: 100 W intelligents\nPorts: 2× USB-C PD 3.0 + 1× USB-A\nTechnologie: GaN II haute efficacité\nSécurité: Monitoring température ActiveShield 2.0\nPoids: 185 g format voyage",
                    Prix = 540,
                    Stock = 24,
                    EstEnVedette = false,
                    GarantieMois = 24,
                    ImageUrl = "https://images.unsplash.com/photo-1583863788434-e58a36330cf0?w=800&q=80",
                    DateAjout = DateTime.UtcNow.AddDays(-1)
                }
            };

            context.Produits.AddRange(produits);
            context.SaveChanges();
        }

        // 4. Codes Promo
        if (!context.CodesPromo.Any())
        {
            context.CodesPromo.AddRange(
                new CodePromo
                {
                    Code = "TECH10",
                    Description = "Remise immédiate de 10 % sur tout le catalogue",
                    PourcentageRemise = 10,
                    MontantMinimum = 0,
                    EstActif = true,
                    DateExpiration = DateTime.UtcNow.AddMonths(6),
                    NombreUtilisations = 3
                },
                new CodePromo
                {
                    Code = "BIENVENUE15",
                    Description = "15 % de réduction dès 1 200 DH d'achat",
                    PourcentageRemise = 15,
                    MontantMinimum = 1200,
                    EstActif = true,
                    DateExpiration = DateTime.UtcNow.AddMonths(3),
                    NombreUtilisations = 1
                },
                new CodePromo
                {
                    Code = "SETUP20",
                    Description = "Offre Pack Setup : 20 % dès 3 000 DH",
                    PourcentageRemise = 20,
                    MontantMinimum = 3000,
                    EstActif = true,
                    DateExpiration = DateTime.UtcNow.AddMonths(2),
                    NombreUtilisations = 1
                }
            );
            context.SaveChanges();
        }

        var users = context.Utilisateurs.ToDictionary(u => u.Email);
        var prods = context.Produits.OrderBy(p => p.Id).ToList();
        var promoTech10 = context.CodesPromo.FirstOrDefault(p => p.Code == "TECH10");

        // 5. Commandes historiques réalistes sur 12 jours (pour courbes Chart.js vivantes dès le démarrage)
        if (!context.Commandes.Any() && prods.Count >= 12)
        {
            var clientMain = users["client@store.ma"];
            var salma = users["salma.bennani@store.ma"];
            var youssef = users["youssef.alami@store.ma"];

            var orders = new List<Commande>
            {
                BuildSeedOrder("TS-2026-0001", clientMain, -11, OrderStatuses.Livree, "Paiement à la livraison", [(prods[0], 1), (prods[1], 1)], promoTech10),
                BuildSeedOrder("TS-2026-0002", salma, -9, OrderStatuses.Livree, "Carte bancaire (simulation CMI)", [(prods[3], 1)], null),
                BuildSeedOrder("TS-2026-0003", youssef, -7, OrderStatuses.Livree, "Paiement à la livraison", [(prods[6], 1), (prods[8], 1)], promoTech10),
                BuildSeedOrder("TS-2026-0004", clientMain, -5, OrderStatuses.Expediee, "Carte bancaire (simulation CMI)", [(prods[10], 1), (prods[11], 1)], null),
                BuildSeedOrder("TS-2026-0005", salma, -4, OrderStatuses.Annulee, "Paiement à la livraison", [(prods[4], 1)], null),
                BuildSeedOrder("TS-2026-0006", youssef, -3, OrderStatuses.Validee, "Paiement à la livraison", [(prods[12], 1)], null),
                BuildSeedOrder("TS-2026-0007", salma, -1, OrderStatuses.EnAttente, "Carte bancaire (simulation CMI)", [(prods[7], 1), (prods[15], 1)], promoTech10),
                BuildSeedOrder("TS-2026-0008", clientMain, 0, OrderStatuses.EnAttente, "Paiement à la livraison", [(prods[13], 1), (prods[15], 2)], null)
            };

            context.Commandes.AddRange(orders);
            context.SaveChanges();
        }

        // 6. Avis Clients réalistes (12 avis)
        if (!context.Avis.Any() && prods.Count >= 10)
        {
            var clientMain = users["client@store.ma"];
            var salma = users["salma.bennani@store.ma"];
            var youssef = users["youssef.alami@store.ma"];

            context.Avis.AddRange(
                new Avis { ProduitId = prods[0].Id, UtilisateurId = clientMain.Id, Note = 5, Titre = "Frappe excellente et finition aluminium solide", Commentaire = "Utilisé tous les jours pour coder : les switchs linéaires sont fluides, la connexion Bluetooth bascule instantanément entre mon PC et mon Mac.", DateCreation = DateTime.UtcNow.AddDays(-8) },
                new Avis { ProduitId = prods[0].Id, UtilisateurId = salma.Id, Note = 4, Titre = "Très bon clavier compact 75 %", Commentaire = "Format super pratique sur un petit bureau, autonomie solide. Juste un petit temps d'adaptation pour les touches fléchées.", DateCreation = DateTime.UtcNow.AddDays(-5) },
                new Avis { ProduitId = prods[1].Id, UtilisateurId = clientMain.Id, Note = 5, Titre = "Incroyablement légère et précise", Commentaire = "On oublie complètement le poids de la souris en main. Aucune latence perceptible et autonomie qui tient plusieurs semaines.", DateCreation = DateTime.UtcNow.AddDays(-7) },
                new Avis { ProduitId = prods[3].Id, UtilisateurId = salma.Id, Note = 5, Titre = "Isolation sonore bluffante en open space", Commentaire = "La réduction de bruit active coupe instantanément le brouhaha autour. Le confort sur 6 heures de travail est parfait.", DateCreation = DateTime.UtcNow.AddDays(-6) },
                new Avis { ProduitId = prods[3].Id, UtilisateurId = youssef.Id, Note = 5, Titre = "Qualité audio Hi-Res irréprochable", Commentaire = "Livraison rapide à Tanger en 24h. Son équilibré et très bonne qualité d'appel en visioconférence.", DateCreation = DateTime.UtcNow.AddDays(-3) },
                new Avis { ProduitId = prods[6].Id, UtilisateurId = youssef.Id, Note = 5, Titre = "Couleurs superbes et 165 Hz ultra fluide", Commentaire = "Passage du 60 Hz au 165 Hz en QHD : énorme différence pour le confort visuel et le montage vidéo.", DateCreation = DateTime.UtcNow.AddDays(-4) },
                new Avis { ProduitId = prods[7].Id, UtilisateurId = salma.Id, Note = 5, Titre = "Remplace deux écrans avec un seul câble USB-C", Commentaire = "La charge 90 W intégrée directement depuis l'écran rend le bureau hyper propre. Qualité d'image irréprochable.", DateCreation = DateTime.UtcNow.AddDays(-2) },
                new Avis { ProduitId = prods[8].Id, UtilisateurId = youssef.Id, Note = 5, Titre = "Vitesse de démarrage fulgurante", Commentaire = "Installé en 5 minutes, débits conformes aux 7 400 Mo/s annoncés sur CrystalDiskMark.", DateCreation = DateTime.UtcNow.AddDays(-5) },
                new Avis { ProduitId = prods[10].Id, UtilisateurId = clientMain.Id, Note = 5, Titre = "Profil XMP 6000 MHz stable du premier coup", Commentaire = "Reconnue immédiatement à 6000 MHz CL30 sur carte mère B650. Aucun souci de chauffe.", DateCreation = DateTime.UtcNow.AddDays(-3) },
                new Avis { ProduitId = prods[12].Id, UtilisateurId = youssef.Id, Note = 5, Titre = "Silencieuse et très efficace en 1440p", Commentaire = "Ne dépasse pas 64°C en charge, super rapport performances/consommation.", DateCreation = DateTime.UtcNow.AddDays(-1) },
                new Avis { ProduitId = prods[13].Id, UtilisateurId = clientMain.Id, Note = 4, Titre = "Station USB-C très complète", Commentaire = "Tous mes écrans et l'Ethernet passent par un seul câble. Chauffe légèrement en charge 85 W mais reste fiable.", DateCreation = DateTime.UtcNow.AddDays(-4) },
                new Avis { ProduitId = prods[15].Id, UtilisateurId = salma.Id, Note = 5, Titre = "Indispensable en déplacement", Commentaire = "Charge mon laptop et mon téléphone en même temps tout en tenant dans la poche.", DateCreation = DateTime.UtcNow.AddDays(-1) }
            );
            context.SaveChanges();
        }

        // 7. Favoris pré-remplis pour le compte client de démo
        if (!context.Favoris.Any() && prods.Count >= 8)
        {
            var clientMain = users["client@store.ma"];
            context.Favoris.AddRange(
                new Favori { UtilisateurId = clientMain.Id, ProduitId = prods[3].Id, DateAjout = DateTime.UtcNow.AddDays(-3) },
                new Favori { UtilisateurId = clientMain.Id, ProduitId = prods[7].Id, DateAjout = DateTime.UtcNow.AddDays(-2) },
                new Favori { UtilisateurId = clientMain.Id, ProduitId = prods[12].Id, DateAjout = DateTime.UtcNow.AddDays(-1) }
            );
            context.SaveChanges();
        }
    }

    private static Commande BuildSeedOrder(
        string reference,
        Utilisateur client,
        int daysOffset,
        string statut,
        string paymentMode,
        List<(Produit Produit, int Qty)> items,
        CodePromo? promo)
    {
        var sousTotal = items.Sum(x => x.Produit.Prix * x.Qty);
        var remise = promo is not null
            ? Math.Round(sousTotal * (promo.PourcentageRemise / 100m), 2, MidpointRounding.AwayFromZero)
            : 0m;
        var net = Math.Max(0m, sousTotal - remise);
        var livraison = net >= Commande.SeuilLivraisonGratuite ? 0m : Commande.FraisLivraisonStandard;

        return new Commande
        {
            Reference = reference,
            UtilisateurId = client.Id,
            DateCommande = DateTime.UtcNow.AddDays(daysOffset),
            DateMiseAJour = statut == OrderStatuses.EnAttente ? null : DateTime.UtcNow.AddDays(daysOffset).AddHours(6),
            SousTotal = sousTotal,
            Remise = remise,
            FraisLivraison = livraison,
            Total = net + livraison,
            CodePromoId = promo?.Id,
            CodePromoUtilise = promo?.Code,
            Statut = statut,
            AdresseLivraison = client.AdresseParDefaut,
            Ville = client.VilleParDefaut,
            Telephone = client.Telephone,
            ModePaiement = paymentMode,
            Lignes = items.Select(x => new LigneCommande
            {
                ProduitId = x.Produit.Id,
                Quantite = x.Qty,
                PrixUnitaire = x.Produit.Prix
            }).ToList()
        };
    }
}
