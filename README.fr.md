# PadCloak

**Cache tes manettes aux jeux, sauf à ceux que tu choisis.**

[English](README.md) · [**Télécharger la dernière version**](../../releases/latest)

![Page Manettes : une manette masquée, une visible](docs/fr-1.png)

Pratique quand un jeu voit ta manette en double (par exemple avec DS4Windows ou reWASD), ou quand une deuxième manette gêne.

**Langues :** français, anglais, espagnol, allemand, italien, polonais, portugais (Brésil), russe, turc.

## Ce que ça fait

- **Masquer une manette** avec un interrupteur, et choisir les applis qui la voient encore.
- **Profils de jeu :** la manette est masquée seulement pendant un jeu. Tes jeux Steam et Epic sont trouvés tout seuls.
- **Bouton Jouer :** il attend que tu rebranches la manette, puis lance le jeu.
- **Test des manettes :** un dessin de ta manette suit les joysticks et les boutons, et le drift est mesuré en %, avec un historique pour voir s'il empire.
- **Test des boutons :** vérifie que chaque bouton, gâchette et joystick répond, pratique avant d'acheter une manette d'occasion.
- **Garder seulement celle-ci :** masque toutes les autres manettes en un clic.
- **Alerte de batterie faible.**
- **Manette en double :** PadCloak repère les outils comme DS4Windows et propose le bon réglage en un clic.
- **« Pourquoi ça marche pas ? »** vérifie tout et te dit quoi faire.
- **Mises à jour en un clic** qui gardent tes réglages.
- Un guide en trois étapes au premier lancement, thème sombre et clair.

| Profils de jeu | Test des manettes |
|---|---|
| ![Page Profils de jeu](docs/fr-2.png) | ![Page Test des manettes](docs/fr-3.png) |

## Installer

1. Télécharge un des deux zips dans [Releases](../../releases/latest) et extrais-le (pas dans Program Files) :
   - `PadCloak-x.y-full.zip` (environ 60 Mo) marche tout de suite. **Prends celui-là si tu hésites.**
   - `PadCloak-x.y.zip` (moins de 1 Mo) a besoin du [.NET Desktop Runtime 8 (x64)](https://dotnet.microsoft.com/download/dotnet/8.0), ou d'une autre version à partir de la 6.
2. Lance `PadCloak.exe` et suis le guide.
3. Si PadCloak dit qu'il manque HidHide, clique sur **Installer HidHide**, suis les étapes, puis redémarre le PC.

Pour Windows 10 ou 11, 64 bits.

## Bon à savoir

- PadCloak utilise le pilote [HidHide](https://github.com/nefarius/HidHide) de Nefarius Software Solutions : c'est lui qui masque les manettes. Garde-le installé. PadCloak est un projet séparé, ni affilié à Nefarius ni approuvé par eux.
- Après avoir masqué une manette ou autorisé une appli, débranche la manette et rebranche-la.
- Ferme la fenêtre de HidHide quand tu utilises PadCloak : le pilote n'accepte qu'une appli à la fois.
- Le test marche avec les manettes Xbox, DualShock 4, DualSense, et la Switch Pro en Bluetooth. La lecture directe des manettes PlayStation et Switch a été écrite d'après leurs formats connus, sans les vraies manettes : [signale](../../issues) tout ce qui est bizarre.
- La version complète contient .NET 6, que Microsoft ne met plus à jour. Pour utiliser un .NET encore suivi, prends la petite version.
- À part le français et l'anglais, les traductions n'ont pas encore été relues par des natifs. Les corrections sont les bienvenues dans [Issues](../../issues).
- PadCloak n'est pas signé : Windows peut afficher un avertissement au premier lancement.
- **Vie privée :** pas de compte, pas de suivi. PadCloak contacte seulement GitHub, au démarrage puis une fois par jour, pour lire le numéro de la dernière version. Ça se coupe dans Réglages. « Signaler un problème » ouvre une page GitHub déjà remplie dans ton navigateur, sans tes noms ni tes jeux : rien n'est envoyé tant que tu ne valides pas.

## Compiler

Avec le SDK .NET 6 ou plus récent :

```
dotnet publish PadCloak -c Release -o dist
dotnet publish PadCloak -c Release -p:Full=true -o dist-full   # avec .NET inclus
dotnet run --project Tests
```

`PadCloak.exe --demo` permet d'essayer l'interface sans toucher au pilote.

## Licence

[MIT](LICENSE) © Yanlici
