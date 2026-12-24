# Architecture RODNEXIS Remote

## Composants
- Rodnexis.Windows (WPF) : application de bureau, tableau de bord,
  liste des appareils, paramètres, session visible et bouton d'arrêt.
- Rodnexis.Mobile (.NET MAUI) : Android puis iOS, contrôle depuis
  le téléphone, même compte que le bureau.
- Rodnexis.Server (ASP.NET Core) : comptes, authentification,
  appareils, autorisations, rôles, signalisation WebRTC,
  journal des connexions.
- Rodnexis.Shared : modèles et contrats communs aux trois autres.

## Communication
- Signalisation via le serveur pour mettre deux appareils en relation.
- Flux d'écran et de contrôle en WebRTC, chiffrés.
- STUN pour traverser les box Internet, TURN en relais si nécessaire.

## Données
- PostgreSQL côté serveur : comptes, appareils, autorisations, journaux.
- SQLite côté client : préférences et données locales.

## Phases
Voir docs/Roadmap.md. On construit dans l'ordre :
préparation, Windows, backend, communication, écran,
contrôle, mobile, fichiers, finalisation.
