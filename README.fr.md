# PadCloak

**Cache tes manettes aux jeux, sauf à ceux que tu choisis.**

[English](README.md) · [**Télécharger la dernière version**](../../releases/latest)

![Page Manettes : une manette masquée, une visible](docs/fr-1.png)

Pratique quand un jeu voit ta manette en double (par exemple avec DS4Windows ou reWASD), ou quand une deuxième manette gêne.

## Ce que ça fait

- **Masquer une manette** avec un interrupteur, et choisir les applis qui la voient encore.
- **Profils de jeu :** la manette est masquée seulement pendant un jeu. Tes jeux Steam et Epic sont trouvés tout seuls.
- **Bouton Jouer :** il attend que tu rebranches la manette, puis lance le jeu.
- **Test des manettes :** un dessin de ta manette suit les joysticks et les boutons, et le drift est mesuré en %.
- **« Pourquoi ça marche pas ? »** vérifie tout et te dit quoi faire.
- **Mises à jour en un clic** qui gardent tes réglages.
- Français et anglais, thème sombre et clair.

| Profils de jeu | Test des manettes |
|---|---|
| ![Page Profils de jeu](docs/fr-2.png) | ![Page Test des manettes](docs/fr-3.png) |

## Installer

1. Télécharge `PadCloak-x.y.zip` dans [Releases](../../releases/latest) et extrais-le (pas dans Program Files).
2. Lance `PadCloak.exe`. Si Windows dit qu'il manque .NET, installe le [.NET Desktop Runtime 8 (x64)](https://dotnet.microsoft.com/download/dotnet/8.0).
3. Si PadCloak dit qu'il manque HidHide, clique sur **Installer HidHide**, suis les étapes, puis redémarre le PC.

Pour Windows 10 ou 11, 64 bits.

## Bon à savoir

- PadCloak utilise le pilote [HidHide](https://github.com/nefarius/HidHide) de Nefarius Software Solutions : c'est lui qui masque les manettes. Garde-le installé. PadCloak est un projet séparé, ni affilié à Nefarius ni approuvé par eux.
- Après avoir masqué une manette ou autorisé une appli, débranche la manette et rebranche-la.
- Ferme la fenêtre de HidHide quand tu utilises PadCloak : le pilote n'accepte qu'une appli à la fois.
- Le test montre seulement les manettes que Windows voit comme des manettes Xbox (XInput). Une manette PlayStation ou Switch a besoin d'un outil qui la convertit.
- PadCloak n'est pas signé : Windows peut afficher un avertissement au premier lancement.
- **Vie privée :** pas de compte, pas de suivi. PadCloak contacte seulement GitHub, au démarrage puis une fois par jour, pour lire le numéro de la dernière version. Ça se coupe dans Réglages.

## Compiler

Avec le SDK .NET 6 ou plus récent :

```
dotnet publish PadCloak -c Release -o dist
dotnet run --project Tests
```

`PadCloak.exe --demo` permet d'essayer l'interface sans toucher au pilote.

## Licence

[MIT](LICENSE) © Yanlici
