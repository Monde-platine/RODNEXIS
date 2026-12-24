# RODNEXIS
RODNEXIS Remote - Secure Remote Desktop Software

# RODNEXIS Remote

Your Devices. Your Control.

Logiciel de contrôle à distance moderne, dans l'esprit d'AnyDesk,
TeamViewer ou RustDesk, avec sa propre identité.

## Principe

Un appareil n'est jamais contrôlé sans l'autorisation explicite
de son propriétaire. Aucun accès caché, aucune session invisible.

## Fonctionnalités visées

- Contrôler un PC Windows depuis un téléphone ou un autre PC
- Partager l'écran en temps réel (réseau local et Internet)
- Parcourir et transférer des fichiers autorisés
- Gérer plusieurs appareils, des autorisations et des sessions depuis un compte

## Technologies

- C# et .NET 10 LTS
- WPF (application Windows)
- .NET MAUI (Android, puis iOS)
- ASP.NET Core (backend)
- WebRTC, signalisation, STUN/TURN
- PostgreSQL (serveur), SQLite (local)

## État du projet

Phase 1 : Préparation.

# Roadmap RODNEXIS Remote

## Phase 1 : Préparation
- [x] 1.1 Outils vérifiés
- [x] 1.2 Outils installés
- [x] 1.3 Git configuré
- [x] 1.4 Dossier et structure créés
- [ ] 1.5 Fichiers de base
- [ ] 1.6 Premier commit
- [ ] 1.7 Dépôt sur GitHub
- [ ] 1.8 Suivi de l'avancement

## Phase 2 : Application Windows
- [ ] Solution .NET et projet Rodnexis.Windows
- [ ] Interface, tableau de bord, appareils, paramètres

## Phase 3 : Backend
- [ ] Serveur ASP.NET Core
- [ ] Comptes, authentification, base de données
- [ ] Rôles et droits d'admin

## Phase 4 : Communication
- [ ] Signalisation, WebRTC, tests entre appareils autorisés

## Phase 5 : Partage d'écran
- [ ] Capture, transmission, affichage distant, performances

## Phase 6 : Contrôle distant
- [ ] Souris et clavier, autorisations, tests de sessions

## Phase 7 : Application mobile
- [ ] Android, adaptation iOS, connexion au backend

## Phase 8 : Fichiers
- [ ] Navigation autorisée, transferts, confirmations

## Phase 9 : Finalisation
- [ ] Tests, corrections, optimisations, documentation, première version