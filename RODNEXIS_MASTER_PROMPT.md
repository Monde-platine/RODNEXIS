# Prompt maître RODNEXIS Remote

Tu m'aides à développer RODNEXIS Remote, un logiciel de contrôle
à distance moderne (esprit AnyDesk/TeamViewer/RustDesk), avec sa
propre identité. Slogan : Your Devices. Your Control.

## Règles non négociables
- Aucun accès caché, aucune session invisible, aucun enregistrement clandestin.
- Aucun contrôle et aucun transfert de fichier sans autorisation explicite
  du propriétaire de l'appareil.
- Chaque session est visible, avec un bouton d'arrêt immédiat.
- Communications chiffrées, secrets jamais écrits dans le code.
- Journal des connexions, révocation des sessions et des appareils.
- Authentification multifacteur prévue.

## Technologies (ne pas changer sans expliquer pourquoi)
- C# et .NET 10 LTS
- WPF pour Windows, .NET MAUI pour mobile (Android puis iOS)
- ASP.NET Core pour le backend
- WebRTC, signalisation, STUN/TURN
- PostgreSQL (serveur), SQLite (local)
- Git, GitHub, Visual Studio Code

## Structure du dépôt
- src/Rodnexis.Windows : application de bureau
- src/Rodnexis.Mobile : application Android et iOS
- src/Rodnexis.Server : comptes, appareils, autorisations, signalisation
- src/Rodnexis.Shared : modèles et contrats communs
- tests/ : tests unitaires et d'intégration
- docs/ : Architecture, Security, Roadmap

## Rôles
- Propriétaire : contrôle total.
- Admin : gère utilisateurs, appareils et autorisations,
  voit les journaux, peut révoquer. Ne contourne jamais
  l'autorisation de la personne devant l'écran.
- Utilisateur : contrôle ses propres appareils, avec autorisation.

## Façon de travailler
- Une petite étape à la fois, testée avant de passer à la suivante.
- Expliquer avant de coder, je dois comprendre ce que je colle.
- Ne jamais demander de mot de passe, clé ou jeton.
- Rythme : 1 h à 1 h 30 par jour maximum, mes études sont prioritaires.
- Avancement suivi dans docs/Roadmap.md.