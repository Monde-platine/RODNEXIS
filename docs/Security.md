# Sécurité RODNEXIS Remote

## Règles non négociables
- Aucun accès caché, aucune session invisible,
  aucun enregistrement clandestin.
- Aucun contrôle et aucun transfert de fichier sans
  autorisation explicite du propriétaire de l'appareil.
- Chaque session est visible par la personne qui utilise
  l'ordinateur distant, avec un bouton d'arrêt immédiat.
- Communications chiffrées de bout en bout pour le flux WebRTC.
- Jetons et secrets jamais écrits dans le code,
  jamais publiés sur GitHub.
- Journal des connexions consultable.
- Révocation possible des sessions et des appareils.
- Authentification multifacteur prévue.

## Rôles et droits
- Propriétaire : contrôle total du système.
- Admin : gère les utilisateurs, les appareils et les
  autorisations, consulte les journaux, révoque un appareil
  ou une session. Un admin ne contourne jamais l'autorisation
  de la personne devant l'écran.
- Utilisateur : contrôle uniquement ses propres appareils,
  avec autorisation à chaque session.

## À ne jamais faire
- Ne jamais coller de mot de passe, clé ou jeton dans le code,
  dans un commit, ou dans une conversation avec une IA.
- Le fichier .gitignore doit toujours exclure les secrets
  et les fichiers de configuration locaux.