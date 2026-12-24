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


## Canaux de communication

RODNEXIS choisit le canal selon la situation et ce que
l'utilisateur veut faire :

- Bluetooth : appareils à proximité (même pièce).
  Découverte, appairage sécurisé, petites commandes,
  télécommande. Pas de partage d'écran, trop lent.
- Wi-Fi / réseau local : même réseau. Contrôle complet
  et partage d'écran en direct, sans passer par Internet.
- Internet : appareils éloignés. WebRTC, signalisation
  via le serveur, relais TURN si nécessaire.

Dans tous les cas, les règles de sécurité s'appliquent :
autorisation explicite, session visible, bouton d'arrêt.

## Smart TV

RODNEXIS pourra aussi piloter les smart TV du réseau local :
allumer, éteindre, volume, chaînes, sources, applications.
Chaque marque a son protocole, on commencera par les plus
ouvertes, Android TV / Google TV.