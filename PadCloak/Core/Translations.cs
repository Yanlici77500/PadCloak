using System;
using System.Collections.Generic;

namespace PadCloak.Core;

/// <summary>
/// Espagnol, allemand et portugais du Brésil. Par groupes de quatre lignes : le texte anglais du code (la clé), puis es, de, pt.
/// {0}, {1}… sont les valeurs du texte anglais, dans son ordre ; \n est un retour à la ligne. Un texte absent s'affiche en anglais.
/// </summary>
public static class Translations
{
    static readonly Dictionary<string, string[]> Table = Load();

    static Dictionary<string, string[]> Load()
    {
        var lines = Data.Replace("\r", "").Split('\n'); var t = new Dictionary<string, string[]>();
        for (int i = 0; i + 3 < lines.Length; i += 4)
            t[Line(lines[i])] = new[] { Line(lines[i + 1]), Line(lines[i + 2]), Line(lines[i + 3]) };
        return t;
        static string Line(string s) => s.Replace("\\n", "\n");
    }

    public static IReadOnlyCollection<string> Keys => Table.Keys;
    public static string? Find(string code, string key) => Array.IndexOf(Order, code) is var i and >= 0 && Table.TryGetValue(key, out var v) ? v[i] : null;
    static readonly string[] Order = { "es", "de", "pt" };

    const string Data = @"Unknown device
Dispositivo desconocido
Unbekanntes Gerät
Dispositivo desconhecido
HidHide is installed, but only works after a restart. Restart the PC.
HidHide está instalado, pero solo funciona después de reiniciar. Reinicia el PC.
HidHide ist installiert, funktioniert aber erst nach einem Neustart. Starte den PC neu.
O HidHide está instalado, mas só funciona depois de reiniciar. Reinicie o PC.
HidHide is not installed. Click “Install HidHide” at the top of the window, then restart the PC.
HidHide no está instalado. Haz clic en «Instalar HidHide» arriba en la ventana y reinicia el PC.
HidHide ist nicht installiert. Klicke oben im Fenster auf „HidHide installieren“ und starte dann den PC neu.
O HidHide não está instalado. Clique em “Instalar HidHide” no topo da janela e reinicie o PC.
Another app is using the driver. Close the HidHide window.
Otra app está usando el controlador. Cierra la ventana de HidHide.
Eine andere App benutzt den Treiber. Schließe das HidHide-Fenster.
Outro app está usando o driver. Feche a janela do HidHide.
The HidHide driver returns an error. Restart the PC. Details: {0}
El controlador HidHide devuelve un error. Reinicia el PC. Detalles: {0}
Der HidHide-Treiber meldet einen Fehler. Starte den PC neu. Details: {0}
O driver HidHide retornou um erro. Reinicie o PC. Detalhes: {0}
The HidHide driver responds.
El controlador HidHide responde.
Der HidHide-Treiber antwortet.
O driver HidHide está respondendo.
No controller is connected. Plug it in, then check again.
No hay ningún mando conectado. Conéctalo y vuelve a comprobar.
Kein Controller angeschlossen. Schließe ihn an und prüfe erneut.
Nenhum controle conectado. Conecte-o e verifique de novo.
Hiding is off. Turn “Hiding” back on at the top of the Controllers page.
La ocultación está desactivada. Vuelve a activar «Ocultación» arriba en la página Mandos.
Das Verstecken ist aus. Schalte „Verstecken“ oben auf der Seite Controller wieder ein.
A ocultação está desligada. Ligue “Ocultação” de novo no topo da página Controles.
No controller is hidden right now. That is normal outside the game: start it with “Play”.
Ahora mismo no hay ningún mando oculto. Es normal fuera del juego: ábrelo con «Jugar».
Gerade ist kein Controller versteckt. Außerhalb des Spiels ist das normal: Starte es mit „Spielen“.
Nenhum controle está oculto agora. Isso é normal fora do jogo: abra-o com “Jogar”.
No controller is hidden. Hide it on the Controllers page.
No hay ningún mando oculto. Ocúltalo en la página Mandos.
Kein Controller ist versteckt. Verstecke ihn auf der Seite Controller.
Nenhum controle está oculto. Oculte-o na página Controles.
Unplug “{0}” and plug it back in so the last change takes effect.
Desconecta «{0}» y vuelve a conectarlo para que se aplique el último cambio.
Trenne „{0}“ und schließe ihn wieder an, damit die letzte Änderung gilt.
Desconecte “{0}” e conecte de novo para que a última mudança tenha efeito.
“{0}” is hidden.
«{0}» está oculto.
„{0}“ ist versteckt.
“{0}” está oculto.
Inverse mode is on with an empty list, so nothing is blocked. Turn it off in Settings.
El modo inverso está activado con la lista vacía, así que no se bloquea nada. Desactívalo en Ajustes.
Der umgekehrte Modus ist mit leerer Liste aktiv, also wird nichts blockiert. Schalte ihn in den Einstellungen aus.
O modo inverso está ligado com a lista vazia, então nada é bloqueado. Desligue-o em Configurações.
Inverse mode is on: only the apps in the list are blocked.
El modo inverso está activado: solo se bloquean las apps de la lista.
Der umgekehrte Modus ist aktiv: Nur die Apps in der Liste werden blockiert.
O modo inverso está ligado: só os apps da lista são bloqueados.
No game may see your hidden controller. If your game or remapper needs it, add it to Allowed apps.
Ningún juego puede ver tu mando oculto. Si tu juego o tu remapeador lo necesita, añádelo a Apps permitidas.
Kein Spiel darf deinen versteckten Controller sehen. Wenn dein Spiel oder Remapper ihn braucht, füge es zu Erlaubte Apps hinzu.
Nenhum jogo pode ver seu controle oculto. Se o jogo ou o remapeador precisar dele, adicione-o em Apps permitidos.
“{0}” is in the app list, but its file no longer exists. Remove it and add the right one.
«{0}» está en la lista de apps, pero su archivo ya no existe. Quítalo y añade el correcto.
„{0}“ steht in der App-Liste, aber die Datei gibt es nicht mehr. Entferne den Eintrag und füge die richtige hinzu.
“{0}” está na lista de apps, mas o arquivo não existe mais. Remova-o e adicione o correto.
The game file for “{0}” was not found. Edit its profile.
No se encontró el archivo del juego «{0}». Edita su perfil.
Die Spieldatei von „{0}“ wurde nicht gefunden. Bearbeite das Profil.
O arquivo do jogo “{0}” não foi encontrado. Edite o perfil dele.
“{0}” is in the allowed apps, so it sees the hidden controller. If you play with it, that is normal. Otherwise, click “Fix” in Game profiles.
«{0}» está en las apps permitidas, así que ve el mando oculto. Si juegas con él, es normal. Si no, haz clic en «Corregir» en Perfiles de juego.
„{0}“ steht in den erlaubten Apps und sieht deshalb den versteckten Controller. Wenn du damit spielst, ist das normal. Sonst klicke in Spielprofile auf „Beheben“.
“{0}” está nos apps permitidos, então vê o controle oculto. Se você joga com ele, é normal. Senão, clique em “Corrigir” em Perfis de jogo.
“{0}” is running, but its profile is off. Turn it on in Game profiles.
«{0}» está abierto, pero su perfil está desactivado. Actívalo en Perfiles de juego.
„{0}“ läuft, aber das Profil ist aus. Schalte es in Spielprofile ein.
“{0}” está aberto, mas o perfil está desligado. Ligue-o em Perfis de jogo.
The “{0}” profile is fine.
El perfil «{0}» está bien.
Das Profil „{0}“ ist in Ordnung.
O perfil “{0}” está certo.
Everything is fine. If the game still sees the controller, close it completely and start it again.
Todo está bien. Si el juego sigue viendo el mando, ciérralo del todo y vuelve a abrirlo.
Alles in Ordnung. Wenn das Spiel den Controller trotzdem sieht, beende es ganz und starte es neu.
Está tudo certo. Se o jogo ainda vir o controle, feche-o por completo e abra de novo.
Try {0} of {1}: move both sticks in a full circle, then let go.
Intento {0} de {1}: haz girar los dos joysticks en un círculo completo y suéltalos.
Versuch {0} von {1}: Drehe beide Sticks einmal ganz im Kreis und lass dann los.
Tentativa {0} de {1}: gire os dois analógicos em um círculo completo e solte.
Try {0} of {1}: let go and don't touch the controller…
Intento {0} de {1}: suelta todo y no toques el mando…
Versuch {0} von {1}: Lass los und berühre den Controller nicht…
Tentativa {0} de {1}: solte tudo e não toque no controle…
normal
normal
normal
normal
slight drift
un poco de drift
leichter Drift
um pouco de drift
strong drift
mucho drift
starker Drift
drift forte
A stick stayed far from the center. If you were holding it, try again. Otherwise, it needs repair.
Un joystick se quedó lejos del centro. Si lo estabas sujetando, repite la prueba. Si no, hay que repararlo.
Ein Stick blieb weit von der Mitte weg. Falls du ihn gehalten hast, versuche es noch einmal. Sonst muss er repariert werden.
Um analógico ficou longe do centro. Se você o estava segurando, tente de novo. Senão, precisa de conserto.
 (before: {0} %)
 (antes: {0} %)
 (vorher: {0} %)
 (antes: {0}%)
Left stick: 
Joystick izquierdo: 
Linker Stick: 
Analógico esquerdo: 
Right stick: 
Joystick derecho: 
Rechter Stick: 
Analógico direito: 
Suggested dead zone in the game: {0}% (0.{1} if the game counts from 0 to 1).
Zona muerta recomendada en el juego: {0} % (0,{1} si el juego cuenta de 0 a 1).
Empfohlene Totzone im Spiel: {0} % (0,{1}, wenn das Spiel von 0 bis 1 zählt).
Zona morta sugerida no jogo: {0}% (0,{1} se o jogo conta de 0 a 1).
Last measured on {0}: left {1}%, right {2}%.
Última medición, el {0}: izquierdo {1} %, derecho {2} %.
Zuletzt gemessen am {0}: links {1} %, rechts {2} %.
Última medição, em {0}: esquerdo {1}%, direito {2}%.
Put the controller down and don't touch it…
Deja el mando quieto y no lo toques…
Lege den Controller hin und berühre ihn nicht…
Deixe o controle parado e não toque nele…
{0} left. Don't touch the controller and stay on this page.\n
Quedan {0}. No toques el mando y quédate en esta página.\n
Noch {0}. Berühre den Controller nicht und bleibe auf dieser Seite.\n
Faltam {0}. Não toque no controle e fique nesta página.\n
Nothing has moved so far.
De momento no se ha movido nada.
Bisher hat sich nichts bewegt.
Nada se moveu até agora.
1 movement seen.
1 movimiento visto.
1 Bewegung gesehen.
1 movimento visto.
{0} movements seen.
{0} movimientos vistos.
{0} Bewegungen gesehen.
{0} movimentos vistos.
\nA button was pressed: try again without holding the controller to be sure.
\nSe tocó un botón: repite sin sujetar el mando para estar seguro.
\nEine Taste wurde gedrückt: Wiederhole es, ohne den Controller zu halten, um sicher zu sein.
\nUm botão foi apertado: repita sem segurar o controle para ter certeza.
Nothing moved by itself in {0}.
Nada se movió solo en {0}.
In {0} hat sich nichts von selbst bewegt.
Nada se moveu sozinho em {0}.
nothing
nada
nichts
nada
1 movement
1 movimiento
1 Bewegung
1 movimento
{0} movements
{0} movimientos
{0} Bewegungen
{0} movimentos
, up to {0}%, the first at {1}
, hasta {0} %, el primero a los {1}
, bis zu {0} %, die erste bei {1}
, até {0}%, o primeiro em {1}
Dead zone to hide them: {0}% (0.{1} if the game counts from 0 to 1).
Zona muerta para taparlos: {0} % (0,{1} si el juego cuenta de 0 a 1).
Totzone, um sie zu verdecken: {0} % (0,{1}, wenn das Spiel von 0 bis 1 zählt).
Zona morta para escondê-los: {0}% (0,{1} se o jogo conta de 0 a 1).
That is too strong for a dead zone: the stick needs cleaning or repair.
Es demasiado para una zona muerta: hay que limpiar o reparar el joystick.
Das ist zu stark für eine Totzone: Der Stick muss gereinigt oder repariert werden.
É forte demais para uma zona morta: o analógico precisa de limpeza ou conserto.
The driver did not save all the requested settings.
El controlador no guardó todos los ajustes pedidos.
Der Treiber hat nicht alle gewünschten Einstellungen gespeichert.
O driver não salvou todas as configurações pedidas.
This file is not a PadCloak backup.
Este archivo no es una copia de seguridad de PadCloak.
Diese Datei ist keine PadCloak-Sicherung.
Este arquivo não é um backup do PadCloak.
PadCloak is installing HidHide. Follow the steps and accept the Windows prompt.
PadCloak está instalando HidHide. Sigue los pasos y acepta el aviso de Windows.
PadCloak installiert HidHide. Folge den Schritten und bestätige die Windows-Abfrage.
O PadCloak está instalando o HidHide. Siga os passos e aceite o aviso do Windows.
HidHide is installed. Restart the PC to finish.
HidHide está instalado. Reinicia el PC para terminar.
HidHide ist installiert. Starte den PC neu, um abzuschließen.
O HidHide está instalado. Reinicie o PC para terminar.
HidHide is not installed. Try again, or use “Download page” in PadCloak.
HidHide no está instalado. Inténtalo de nuevo o usa «Página de descarga» en PadCloak.
HidHide ist nicht installiert. Versuche es erneut oder nutze „Download-Seite“ in PadCloak.
O HidHide não está instalado. Tente de novo ou use “Página de download” no PadCloak.
yes
sí
ja
sim
no
no
nein
não
, virtual
, virtual
, virtuell
, virtual
, hidden
, oculto
, versteckt
, oculto
**What isn't working:**\n(write here what you wanted to do and what happens)
**Qué no funciona:**\n(escribe aquí qué querías hacer y qué pasa)
**Was nicht funktioniert:**\n(schreibe hier, was du tun wolltest und was passiert)
**O que não funciona:**\n(escreva aqui o que você queria fazer e o que acontece)
Hiding: {0} · Inverse mode: {1} · Apps: {2} · Profiles: {3}
Ocultación: {0} · Modo inverso: {1} · Apps: {2} · Perfiles: {3}
Verstecken: {0} · Umgekehrter Modus: {1} · Apps: {2} · Profile: {3}
Ocultação: {0} · Modo inverso: {1} · Apps: {2} · Perfis: {3}
- no controller
- ningún mando
- kein Controller
- nenhum controle
the downloaded file is not the right one.
el archivo descargado no es el correcto.
die heruntergeladene Datei ist nicht die richtige.
o arquivo baixado não é o correto.
wired
con cable
kabelgebunden
com fio
battery empty
batería vacía
Akku leer
bateria vazia
battery low
batería baja
Akku schwach
bateria fraca
battery medium
batería media
Akku mittel
bateria média
battery full
batería llena
Akku voll
bateria cheia
Cancel
Cancelar
Abbrechen
Cancelar
Browse…
Examinar…
Durchsuchen…
Procurar…
Games and apps
Juegos y apps
Spiele und Apps
Jogos e apps
Already open…
Ya abierto…
Schon offen…
Já aberto…
Remove
Quitar
Entfernen
Remover
Remove {0}
Quitar {0}
{0} entfernen
Remover {0}
Choose
Elegir
Auswählen
Escolher
Search
Buscar
Suchen
Pesquisar
Searching…
Buscando…
Suche läuft…
Pesquisando…
Running apps
Apps abiertas
Laufende Apps
Apps abertos
No apps found.
No se encontró ninguna app.
Keine Apps gefunden.
Nenhum app encontrado.
Which controller shows up twice?
¿Qué mando aparece dos veces?
Welcher Controller erscheint doppelt?
Qual controle aparece duas vezes?
My Steam and Epic games
Mis juegos de Steam y Epic
Meine Steam- und Epic-Spiele
Meus jogos da Steam e da Epic
No games found. Use “New profile” and choose the game's file.
No se encontró ningún juego. Usa «Perfil nuevo» y elige el archivo del juego.
Keine Spiele gefunden. Nutze „Neues Profil“ und wähle die Spieldatei aus.
Nenhum jogo encontrado. Use “Novo perfil” e escolha o arquivo do jogo.
Why isn't it working?
¿Por qué no funciona?
Warum klappt es nicht?
Por que não funciona?
Check again
Comprobar otra vez
Erneut prüfen
Verificar de novo
Close
Cerrar
Schließen
Fechar
Report a problem
Informar de un problema
Problem melden
Relatar um problema
Checking…
Comprobando…
Wird geprüft…
Verificando…
Problem
Problema
Problem
Problema
Note
Nota
Hinweis
Observação
Rename
Cambiar nombre
Umbenennen
Renomear
Save
Guardar
Speichern
Salvar
Device name
Nombre del dispositivo
Gerätename
Nome do dispositivo
Name
Nombre
Name
Nome
Leave empty to go back to “{0}”.
Déjalo vacío para volver a «{0}».
Leer lassen, um zu „{0}“ zurückzukehren.
Deixe vazio para voltar a “{0}”.
Edit profile
Editar perfil
Profil bearbeiten
Editar perfil
New profile
Perfil nuevo
Neues Profil
Novo perfil
Profile name
Nombre del perfil
Profilname
Nome do perfil
Game file
Archivo del juego
Spieldatei
Arquivo do jogo
Controllers to hide during this game (the others will be visible)
Mandos que se ocultan durante este juego (los demás serán visibles)
Controller, die in diesem Spiel versteckt werden (die anderen bleiben sichtbar)
Controles a ocultar durante este jogo (os outros ficarão visíveis)
 (virtual)
 (virtual)
 (virtuell)
 (virtual)
 (unplugged)
 (desconectado)
 (getrennt)
 (desconectado)
 (unknown to Windows)
 (desconocido para Windows)
 (Windows unbekannt)
 (desconhecido pelo Windows)
No known controllers. Plug one in and try again.
Ningún mando conocido. Conecta uno e inténtalo de nuevo.
Kein bekannter Controller. Schließe einen an und versuche es erneut.
Nenhum controle conhecido. Conecte um e tente de novo.
Apps allowed during this game, such as a remapper
Apps permitidas durante este juego, por ejemplo un remapeador
Apps, die in diesem Spiel erlaubt sind, zum Beispiel ein Remapper
Apps permitidos durante este jogo, por exemplo um remapeador
Choose the game's .exe file.
Elige el archivo .exe del juego.
Wähle die .exe-Datei des Spiels aus.
Escolha o arquivo .exe do jogo.
The game itself is in the allowed apps, so it would see the controller. Remove it from that list.
El propio juego está en las apps permitidas, así que vería el mando. Quítalo de esa lista.
Das Spiel selbst steht in den erlaubten Apps und würde den Controller sehen. Entferne es aus dieser Liste.
O próprio jogo está nos apps permitidos, então veria o controle. Remova-o dessa lista.
Game
Juego
Spiel
Jogo
Drift history
Historial del drift
Drift-Verlauf
Histórico do drift
Lower is better. If it climbs over the months, the stick is wearing out.
Cuanto más bajo, mejor. Si sube con los meses, el joystick se está desgastando.
Je niedriger, desto besser. Steigt es über die Monate, nutzt sich der Stick ab.
Quanto mais baixo, melhor. Se subir com os meses, o analógico está se desgastando.
Measure the drift again in a few weeks: the curve will show up here.
Vuelve a medir el drift dentro de unas semanas: la curva aparecerá aquí.
Miss den Drift in ein paar Wochen noch einmal: Dann erscheint hier die Kurve.
Meça o drift de novo daqui a algumas semanas: a curva vai aparecer aqui.
Date
Fecha
Datum
Data
Left
Izquierdo
Links
Esquerdo
Right
Derecho
Rechts
Direito
Drift curve, detailed in the list below
Curva del drift, detallada en la lista de abajo
Drift-Kurve, Einzelwerte in der Liste darunter
Curva do drift, detalhada na lista abaixo
Left stick
Joystick izquierdo
Linker Stick
Analógico esquerdo
Right stick
Joystick derecho
Rechter Stick
Analógico direito
Getting started
Primeros pasos
Erste Schritte
Primeiros passos
Finish
Terminar
Fertig
Concluir
Later
Más tarde
Später
Mais tarde
Install HidHide
Instalar HidHide
HidHide installieren
Instalar HidHide
The small free driver that hides controllers. You install it once and it must stay installed.
El pequeño controlador gratuito que oculta los mandos. Se instala una sola vez y debe quedarse instalado.
Der kleine kostenlose Treiber, der Controller versteckt. Du installierst ihn einmal, und er muss installiert bleiben.
O pequeno driver gratuito que oculta os controles. Você instala uma vez e ele precisa continuar instalado.
The controller to hide
El mando que quieres ocultar
Der Controller, der versteckt wird
O controle a ocultar
Tick the controller that games should no longer see.
Marca el mando que los juegos ya no deben ver.
Hake den Controller an, den Spiele nicht mehr sehen sollen.
Marque o controle que os jogos não devem mais ver.
Who can still see it?
¿Quién puede seguir viéndolo?
Wer darf ihn noch sehen?
Quem ainda pode vê-lo?
Add your remapper (DS4Windows, reWASD…) or the game that should keep this controller. You can leave this empty and do it later.
Añade tu remapeador (DS4Windows, reWASD…) o el juego que debe conservar este mando. Puedes dejarlo vacío y hacerlo más tarde.
Füge deinen Remapper (DS4Windows, reWASD…) oder das Spiel hinzu, das diesen Controller behalten soll. Du kannst das leer lassen und später machen.
Adicione seu remapeador (DS4Windows, reWASD…) ou o jogo que deve manter este controle. Você pode deixar vazio e fazer depois.
All good, it is installed and working.
Todo bien, está instalado y funciona.
Alles gut, er ist installiert und läuft.
Tudo certo, está instalado e funcionando.
Installed. Restart the PC, then open PadCloak again: this guide is also in Settings.
Instalado. Reinicia el PC y vuelve a abrir PadCloak: esta guía también está en Ajustes.
Installiert. Starte den PC neu und öffne PadCloak wieder: Diese Anleitung findest du auch in den Einstellungen.
Instalado. Reinicie o PC e abra o PadCloak de novo: este guia também está em Configurações.
It is not installed yet.
Todavía no está instalado.
Er ist noch nicht installiert.
Ainda não está instalado.
It is busy. Close the HidHide window.
Está ocupado. Cierra la ventana de HidHide.
Er ist belegt. Schließe das HidHide-Fenster.
Está ocupado. Feche a janela do HidHide.
Plug in your controller: it will show up here.
Conecta tu mando: aparecerá aquí.
Schließe deinen Controller an: Er erscheint dann hier.
Conecte seu controle: ele vai aparecer aqui.
Three steps and you're ready.
Tres pasos y listo.
Drei Schritte, und du bist startklar.
Três passos e pronto.
Vibrate
Vibrar
Vibrieren
Vibrar
Vibrate controller {0}
Hacer vibrar el mando {0}
Controller {0} vibrieren lassen
Vibrar o controle {0}
Watch for 5 min
Vigilar 5 min
5 Min. beobachten
Observar por 5 min
History
Historial
Verlauf
Histórico
With this connection, stick positions are approximate, so drift can't be measured.
Con esta conexión, la posición de los joysticks es aproximada, así que no se puede medir el drift.
Bei dieser Verbindung sind die Stick-Positionen nur ungefähr, daher lässt sich der Drift nicht messen.
Com esta conexão, a posição dos analógicos é aproximada, então não dá para medir o drift.
Stop
Parar
Stopp
Parar
Measure drift
Medir el drift
Drift messen
Medir o drift
Open PadCloak
Abrir PadCloak
PadCloak öffnen
Abrir o PadCloak
Hiding on
Ocultación activada
Verstecken aktiv
Ocultação ligada
Quit
Salir
Beenden
Sair
PadCloak: profile {0}
PadCloak: perfil {0}
PadCloak: Profil {0}
PadCloak: perfil {0}
PadCloak: hiding on
PadCloak: ocultación activada
PadCloak: Verstecken an
PadCloak: ocultação ligada
PadCloak: hiding off
PadCloak: ocultación desactivada
PadCloak: Verstecken aus
PadCloak: ocultação desligada
PadCloak can't write its settings to:\n{0}\n\nMove PadCloak.exe to a folder you can write to.
PadCloak no puede guardar sus ajustes en:\n{0}\n\nMueve PadCloak.exe a una carpeta donde puedas escribir.
PadCloak kann seine Einstellungen hier nicht speichern:\n{0}\n\nVerschiebe PadCloak.exe in einen Ordner, in den du schreiben darfst.
O PadCloak não consegue salvar as configurações em:\n{0}\n\nMova o PadCloak.exe para uma pasta em que você possa gravar.
Error: 
Error: 
Fehler: 
Erro: 
Hidden
Oculto
Versteckt
Oculto
For this to work, turn the controller off and on again, or unplug it and plug it back in.
Para que funcione, apaga el mando y vuelve a encenderlo, o desconéctalo y conéctalo de nuevo.
Damit es klappt, schalte den Controller aus und wieder ein, oder trenne ihn und schließe ihn wieder an.
Para funcionar, desligue o controle e ligue de novo, ou desconecte e conecte outra vez.
Rename {0}
Cambiar nombre de {0}
{0} umbenennen
Renomear {0}
Hide {0}
Ocultar {0}
{0} verstecken
Ocultar {0}
Turn {0} on automatically
Activar {0} automáticamente
{0} automatisch aktivieren
Ativar {0} automaticamente
Hiding is on.
Ocultación activada.
Verstecken ist an.
Ocultação ligada.
Hiding is off.
Ocultación desactivada.
Verstecken ist aus.
Ocultação desligada.
 For this to work, unplug your controller and plug it back in.
 Para que funcione, desconecta el mando y vuelve a conectarlo.
 Damit es klappt, trenne den Controller und schließe ihn wieder an.
 Para funcionar, desconecte o controle e conecte de novo.
Change not applied: the driver is busy. Close the HidHide window and try again.
Cambio no aplicado: el controlador está ocupado. Cierra la ventana de HidHide e inténtalo de nuevo.
Änderung nicht übernommen: Der Treiber ist belegt. Schließe das HidHide-Fenster und versuche es erneut.
Mudança não aplicada: o driver está ocupado. Feche a janela do HidHide e tente de novo.
Change not applied: the HidHide driver was not found.
Cambio no aplicado: no se encontró el controlador HidHide.
Änderung nicht übernommen: Der HidHide-Treiber wurde nicht gefunden.
Mudança não aplicada: o driver HidHide não foi encontrado.
Change not applied. 
Cambio no aplicado. 
Änderung nicht übernommen. 
Mudança não aplicada. 
battery {0}%
batería {0} %
Akku {0} %
bateria {0}%
Xbox controller
Mando Xbox
Xbox Controller
Controle Xbox
PadCloak {0} is installed. See “What's new” for details.
PadCloak {0} está instalado. Todo se explica en «Novedades».
PadCloak {0} ist installiert. Mehr dazu unter „Neuigkeiten“.
O PadCloak {0} está instalado. Veja tudo em “Novidades”.
Driver settings are unavailable right now.
Los ajustes del controlador no están disponibles por ahora.
Die Treibereinstellungen sind gerade nicht verfügbar.
As configurações do driver não estão disponíveis agora.
Active profile: {0}
Perfil activo: {0}
Aktives Profil: {0}
Perfil ativo: {0}
Hiding is off: games see everything.
La ocultación está desactivada: los juegos lo ven todo.
Verstecken ist aus: Spiele sehen alles.
A ocultação está desligada: os jogos veem tudo.
No connected controller is hidden.
Ningún mando conectado está oculto.
Kein angeschlossener Controller ist versteckt.
Nenhum controle conectado está oculto.
1 controller hidden from games.
1 mando oculto a los juegos.
1 Controller vor Spielen versteckt.
1 controle oculto dos jogos.
{0} controllers hidden from games.
{0} mandos ocultos a los juegos.
{0} Controller vor Spielen versteckt.
{0} controles ocultos dos jogos.
Blocked apps
Apps bloqueadas
Blockierte Apps
Apps bloqueados
Allowed apps
Apps permitidas
Erlaubte Apps
Apps permitidos
Inverse mode: only these apps can't see hidden controllers.
Modo inverso: solo estas apps no ven los mandos ocultos.
Umgekehrter Modus: Nur diese Apps sehen versteckte Controller nicht.
Modo inverso: só estes apps não veem os controles ocultos.
These apps can see hidden controllers. Add your remapper (DS4Windows, reWASD…) or a game that needs direct access.
Estas apps ven los mandos ocultos. Añade aquí tu remapeador (DS4Windows, reWASD…) o un juego que necesite acceso directo.
Diese Apps sehen versteckte Controller. Füge deinen Remapper (DS4Windows, reWASD…) oder ein Spiel hinzu, das direkten Zugriff braucht.
Estes apps veem os controles ocultos. Adicione seu remapeador (DS4Windows, reWASD…) ou um jogo que precise de acesso direto.
This game is in the allowed apps, so it still sees hidden controllers.
Este juego está en las apps permitidas, así que sigue viendo los mandos ocultos.
Dieses Spiel steht in den erlaubten Apps und sieht versteckte Controller deshalb trotzdem.
Este jogo está nos apps permitidos, então ainda vê os controles ocultos.
Active
Activo
Aktiv
Ativo
Game file not found.
No se encontró el archivo del juego.
Spieldatei nicht gefunden.
Arquivo do jogo não encontrado.
No controllers hidden
Ningún mando oculto
Kein Controller versteckt
Nenhum controle oculto
Hides: 
Oculta: 
Versteckt: 
Oculta: 
  ·  Allows: 
  ·  Permite: 
  ·  Erlaubt: 
  ·  Permite: 
{0} creates a copy of your controller, but the real one is still visible: {1}. A game may therefore see two. PadCloak can hide the real one from everything except {2}.
{0} crea una copia de tu mando, pero el real sigue visible: {1}. Por eso un juego puede ver dos. PadCloak puede ocultar el real a todos, menos a {2}.
{0} erstellt eine Kopie deines Controllers, aber der echte ist noch sichtbar: {1}. Ein Spiel sieht dann vielleicht zwei. PadCloak kann den echten vor allen außer {2} verstecken.
O {0} cria uma cópia do seu controle, mas o verdadeiro ainda está visível: {1}. Por isso um jogo pode ver dois. O PadCloak pode ocultar o verdadeiro de todos, menos do {2}.
PadCloak {0} is available.
PadCloak {0} está disponible.
PadCloak {0} ist verfügbar.
O PadCloak {0} está disponível.
Dark theme
Tema oscuro
Dunkles Design
Tema escuro
Light theme
Tema claro
Helles Design
Tema claro
Each shortcut is a tiny file: desktop on {0}, Start menu on {1}.
Cada acceso directo es un archivo muy pequeño: escritorio en {0}, menú Inicio en {1}.
Jede Verknüpfung ist eine winzige Datei: Desktop auf {0}, Startmenü auf {1}.
Cada atalho é um arquivo bem pequeno: área de trabalho em {0}, menu Iniciar em {1}.
Clean up {0} old device(s)
Limpiar {0} dispositivo(s) antiguo(s)
{0} alte(s) Gerät(e) aufräumen
Limpar {0} dispositivo(s) antigo(s)
Installing HidHide
Instalando HidHide
HidHide wird installiert
Instalando o HidHide
Follow the steps in the windows that open. Save your work: the PC will need a restart at the end.
Sigue los pasos en las ventanas que se abren. Guarda tu trabajo: habrá que reiniciar el PC al final.
Folge den Schritten in den Fenstern, die sich öffnen. Speichere deine Arbeit: Am Ende muss der PC neu gestartet werden.
Siga os passos nas janelas que se abrirem. Salve seu trabalho: será preciso reiniciar o PC no final.
Restart the PC to finish
Reinicia el PC para terminar
PC neu starten, um abzuschließen
Reinicie o PC para terminar
HidHide is installed, but it only starts working after a restart. If this message comes back afterwards, reinstall it.
HidHide está instalado, pero solo empieza a funcionar después de reiniciar. Si este mensaje vuelve a salir, reinstálalo.
HidHide ist installiert, läuft aber erst nach einem Neustart. Wenn diese Meldung danach wiederkommt, installiere es neu.
O HidHide está instalado, mas só começa a funcionar depois de reiniciar. Se esta mensagem voltar, reinstale-o.
HidHide is missing
Falta HidHide
HidHide fehlt
Falta o HidHide
HidHide is the small free driver that hides controllers. Without it, PadCloak can't hide anything. Install it once, restart the PC, and keep it: you won't need to open its app.
HidHide es el pequeño controlador gratuito que oculta los mandos. Sin él, PadCloak no puede ocultar nada. Instálalo una sola vez, reinicia el PC y consérvalo: no tendrás que abrir su app.
HidHide ist der kleine kostenlose Treiber, der Controller versteckt. Ohne ihn kann PadCloak nichts verstecken. Installiere ihn einmal, starte den PC neu und behalte ihn: Seine App musst du nicht öffnen.
O HidHide é o pequeno driver gratuito que oculta os controles. Sem ele, o PadCloak não consegue ocultar nada. Instale uma vez, reinicie o PC e mantenha-o: você não precisará abrir o app dele.
Another app is using the driver, probably the HidHide window. Close it and PadCloak will carry on by itself.
Otra app está usando el controlador, seguramente la ventana de HidHide. Ciérrala y PadCloak seguirá solo.
Eine andere App benutzt den Treiber, wahrscheinlich das HidHide-Fenster. Schließe es, dann macht PadCloak von selbst weiter.
Outro app está usando o driver, provavelmente a janela do HidHide. Feche-a e o PadCloak continua sozinho.
The HidHide driver returned an error: 
El controlador HidHide devolvió un error: 
Der HidHide-Treiber hat einen Fehler gemeldet: 
O driver HidHide retornou um erro: 
Demo mode: nothing is really hidden.
Modo demo: no se oculta nada de verdad.
Demo-Modus: Es wird nichts wirklich versteckt.
Modo demo: nada é ocultado de verdade.
Reinstall HidHide
Reinstalar HidHide
HidHide neu installieren
Reinstalar HidHide
Installed. Keep it: it is what hides the controllers, and PadCloak doesn't work without it. You don't need to open its app. Free driver by Nefarius Software Solutions.
Instalado. Consérvalo: es lo que oculta los mandos y PadCloak no funciona sin él. No necesitas abrir su app. Controlador gratuito de Nefarius Software Solutions.
Installiert. Behalte ihn: Er versteckt die Controller, und PadCloak funktioniert nicht ohne ihn. Seine App musst du nicht öffnen. Kostenloser Treiber von Nefarius Software Solutions.
Instalado. Mantenha-o: é ele que oculta os controles, e o PadCloak não funciona sem ele. Você não precisa abrir o app dele. Driver gratuito da Nefarius Software Solutions.
Installed, waiting for a PC restart.
Instalado, falta reiniciar el PC.
Installiert, der PC muss noch neu gestartet werden.
Instalado, falta reiniciar o PC.
Not installed. Click “Install HidHide” at the top of the window.
No está instalado. Haz clic en «Instalar HidHide» arriba en la ventana.
Nicht installiert. Klicke oben im Fenster auf „HidHide installieren“.
Não está instalado. Clique em “Instalar HidHide” no topo da janela.
Unplugged. Will be hidden when plugged in.
Desconectado. Se ocultará al conectarlo.
Getrennt. Wird beim Anschließen versteckt.
Desconectado. Será ocultado quando for conectado.
Unplugged
Desconectado
Getrennt
Desconectado
Unknown state: the driver is not responding
Estado desconocido: el controlador no responde
Status unbekannt: Der Treiber antwortet nicht
Estado desconhecido: o driver não responde
Paused: hiding is off
En pausa: la ocultación está desactivada
Pausiert: Verstecken ist aus
Em pausa: a ocultação está desligada
Hidden (demo)
Oculto (demo)
Versteckt (Demo)
Oculto (demo)
Hidden from the apps in the list
Oculto a las apps de la lista
Vor den Apps in der Liste versteckt
Oculto dos apps da lista
Hidden from games
Oculto a los juegos
Vor Spielen versteckt
Oculto dos jogos
Visible to all games
Visible para todos los juegos
Für alle Spiele sichtbar
Visível para todos os jogos
  ·  Battery {0}%
  ·  Batería {0} %
  ·  Akku {0} %
  ·  Bateria {0}%
“{0}” is not a controller. Its special keys or software may stop working while it is hidden. Hide it anyway?
«{0}» no es un mando. Sus teclas especiales o su software pueden dejar de funcionar mientras esté oculto. ¿Ocultarlo de todos modos?
„{0}“ ist kein Controller. Sondertasten oder Software funktionieren vielleicht nicht, solange das Gerät versteckt ist. Trotzdem verstecken?
“{0}” não é um controle. As teclas especiais ou o software dele podem parar de funcionar enquanto estiver oculto. Ocultar mesmo assim?
For this to work, reconnect the controller as shown in orange. If the game is open, restart it too.
Para que funcione, vuelve a conectar el mando como se indica en naranja. Si el juego está abierto, reinícialo también.
Damit es klappt, schließe den Controller neu an, wie in Orange angezeigt. Wenn das Spiel offen ist, starte es auch neu.
Para funcionar, reconecte o controle como indicado em laranja. Se o jogo estiver aberto, reinicie-o também.
Couldn't add (not found or on the network): {0}
No se pudo añadir (no encontrado o en la red): {0}
Hinzufügen nicht möglich (nicht gefunden oder im Netzwerk): {0}
Não foi possível adicionar (não encontrado ou na rede): {0}
Read the message on the GitHub page before you send it: it will be public. You need a GitHub account, which is free.
Lee el mensaje en la página de GitHub antes de enviarlo: será público. Necesitas una cuenta de GitHub, que es gratis.
Lies die Nachricht auf der GitHub-Seite, bevor du sie abschickst: Sie ist öffentlich. Du brauchst ein kostenloses GitHub-Konto.
Leia a mensagem na página do GitHub antes de enviar: ela será pública. Você precisa de uma conta no GitHub, que é grátis.
Couldn't add (not found or on the network): 
No se pudo añadir (no encontrado o en la red): 
Hinzufügen nicht möglich (nicht gefunden oder im Netzwerk): 
Não foi possível adicionar (não encontrado ou na rede): 
Drop an .exe file (not a shortcut).
Suelta aquí un archivo .exe (no un acceso directo).
Ziehe eine .exe-Datei hierher (keine Verknüpfung).
Solte um arquivo .exe (não um atalho).
Remove “{0}” from the allowed apps?\n\nThe game will no longer see: {1}. You will need another controller or a remapper to play.
¿Quitar «{0}» de las apps permitidas?\n\nEl juego dejará de ver: {1}. Necesitarás otro mando o un remapeador para jugar.
„{0}“ aus den erlaubten Apps entfernen?\n\nDas Spiel sieht dann nicht mehr: {1}. Zum Spielen brauchst du einen anderen Controller oder einen Remapper.
Remover “{0}” dos apps permitidos?\n\nO jogo não verá mais: {1}. Você precisará de outro controle ou de um remapeador para jogar.
Delete the profile “{0}”?
¿Eliminar el perfil «{0}»?
Profil „{0}“ löschen?
Excluir o perfil “{0}”?
“{0}” is starting.
«{0}» se está abriendo.
„{0}“ startet gerade.
“{0}” está abrindo.
“{0}” is already open. Unplug {1}, plug it back in, and restart the game.
«{0}» ya está abierto. Desconecta {1}, vuelve a conectarlo y reinicia el juego.
„{0}“ läuft bereits. Trenne {1}, schließe ihn wieder an und starte das Spiel neu.
“{0}” já está aberto. Desconecte {1}, conecte de novo e reinicie o jogo.
“{0}” is already open.
«{0}» ya está abierto.
„{0}“ läuft bereits.
“{0}” já está aberto.
The game didn't start: 
El juego no se abrió: 
Das Spiel ist nicht gestartet: 
O jogo não abriu: 
Unplug {0}, then plug it back into the same port. “{1}” will start by itself.
Desconecta {0} y vuelve a conectarlo en el mismo puerto. «{1}» se abrirá solo.
Trenne {0} und schließe ihn am selben Anschluss wieder an. „{1}“ startet dann von selbst.
Desconecte {0} e conecte de novo na mesma porta. “{1}” vai abrir sozinho.
All good: “{0}” is plugged back in and visible to games.
Listo: «{0}» está conectado de nuevo y visible para los juegos.
Alles gut: „{0}“ ist wieder angeschlossen und für Spiele sichtbar.
Pronto: “{0}” foi reconectado e está visível para os jogos.
All good: “{0}” is plugged back in and hidden from games.
Listo: «{0}» está conectado de nuevo y oculto a los juegos.
Alles gut: „{0}“ ist wieder angeschlossen und vor Spielen versteckt.
Pronto: “{0}” foi reconectado e está oculto dos jogos.
All good: “{0}” is plugged back in and the change is applied.
Listo: «{0}» está conectado de nuevo y el cambio se ha aplicado.
Alles gut: „{0}“ ist wieder angeschlossen und die Änderung gilt.
Pronto: “{0}” foi reconectado e a mudança foi aplicada.
“{0}” was not started.
No se abrió «{0}».
„{0}“ wurde nicht gestartet.
“{0}” não foi aberto.
You already have the latest version.
Ya tienes la última versión.
Du hast schon die neueste Version.
Você já tem a versão mais recente.
Couldn't check. Look at your Internet connection and try again later.
No se pudo comprobar. Revisa tu conexión a Internet e inténtalo más tarde.
Prüfung nicht möglich. Sieh nach deiner Internetverbindung und versuche es später noch einmal.
Não foi possível verificar. Confira sua conexão com a Internet e tente mais tarde.
Downloading… PadCloak will restart by itself.
Descargando… PadCloak se reiniciará solo.
Wird heruntergeladen… PadCloak startet von selbst neu.
Baixando… O PadCloak vai reiniciar sozinho.
Couldn't update, your version is unchanged: 
No se pudo actualizar, tu versión no ha cambiado: 
Update nicht möglich, deine Version ist unverändert: 
Não foi possível atualizar, sua versão não mudou: 
Shortcut not changed: 
Acceso directo sin cambios: 
Verknüpfung nicht geändert: 
Atalho não alterado: 
Ctrl + Alt + H is already used by another app.
Otra app ya usa Ctrl + Alt + H.
Strg + Alt + H wird schon von einer anderen App benutzt.
Ctrl + Alt + H já é usado por outro app.
Put the driver back as it was when PadCloak first ran?
¿Dejar el controlador como estaba cuando se abrió PadCloak por primera vez?
Den Treiber so zurücksetzen, wie er beim ersten Start von PadCloak war?
Deixar o driver como estava quando o PadCloak foi aberto pela primeira vez?
PadCloak backup
Copia de seguridad de PadCloak
PadCloak-Sicherung
Backup do PadCloak
Backup saved.
Copia guardada.
Sicherung gespeichert.
Backup salvo.
Replace your current settings and profiles with the ones in this file?
¿Sustituir tus ajustes y perfiles actuales por los de este archivo?
Deine aktuellen Einstellungen und Profile durch die aus dieser Datei ersetzen?
Substituir suas configurações e perfis atuais pelos deste arquivo?
Backup imported.
Copia importada.
Sicherung importiert.
Backup importado.
Windows doesn't have the automatic install tool. Get the .exe file from the page that opens.
Windows no tiene la herramienta de instalación automática. Descarga el archivo .exe en la página que se abre.
Windows hat das automatische Installationswerkzeug nicht. Lade die .exe-Datei von der Seite, die sich öffnet.
O Windows não tem a ferramenta de instalação automática. Baixe o arquivo .exe na página que se abrir.
The installation didn't start: 
La instalación no empezó: 
Die Installation ist nicht gestartet: 
A instalação não começou: 
PadCloak keeps running here. Right-click the icon to quit.
PadCloak sigue aquí. Haz clic derecho en el icono para salir.
PadCloak läuft hier weiter. Rechtsklick auf das Symbol zum Beenden.
O PadCloak continua aqui. Clique com o botão direito no ícone para sair.
Undo last change
Deshacer el último cambio
Letzte Änderung rückgängig
Desfazer a última mudança
Change language
Cambiar idioma
Sprache ändern
Mudar idioma
Controllers
Mandos
Controller
Controles
Game profiles
Perfiles de juego
Spielprofile
Perfis de jogo
Controller test
Prueba de mandos
Controller-Test
Teste de controles
What's new
Novedades
Neuigkeiten
Novidades
Settings
Ajustes
Einstellungen
Configurações
Update
Actualizar
Aktualisieren
Atualizar
Download page
Página de descarga
Download-Seite
Página de download
Hiding
Ocultación
Verstecken
Ocultação
Your controller may show up twice
Puede que tu mando aparezca dos veces
Dein Controller erscheint vielleicht doppelt
Seu controle pode aparecer duas vezes
Fix it now
Arreglarlo ahora
Jetzt beheben
Resolver agora
Don't suggest again
No volver a sugerir
Nicht mehr vorschlagen
Não sugerir de novo
Also hide this model on another port
Ocultar también este modelo en otro puerto
Dieses Modell auch an anderen Anschlüssen verstecken
Ocultar também este modelo em outra porta
Also show other devices (keyboard, headset…) and unplugged controllers
Mostrar también otros dispositivos (teclado, auriculares…) y mandos desconectados
Auch andere Geräte (Tastatur, Headset…) und getrennte Controller zeigen
Mostrar também outros dispositivos (teclado, headset…) e controles desconectados
Pick a running app
Elegir una app abierta
Laufende App wählen
Escolher um app aberto
File not found: the app was moved or deleted.
Archivo no encontrado: la app se movió o se eliminó.
Datei nicht gefunden: Die App wurde verschoben oder gelöscht.
Arquivo não encontrado: o app foi movido ou excluído.
Always allowed, so the controller test works.
Siempre permitida, para que funcione la prueba de mandos.
Immer erlaubt, damit der Controller-Test funktioniert.
Sempre permitido, para que o teste de controles funcione.
No apps yet. You can also drop an .exe onto this window.
Todavía no hay apps. También puedes soltar un .exe en esta ventana.
Noch keine Apps. Du kannst auch eine .exe in dieses Fenster ziehen.
Nenhum app ainda. Você também pode soltar um .exe nesta janela.
Pick a Steam or Epic game
Elegir un juego de Steam o Epic
Steam- oder Epic-Spiel wählen
Escolher um jogo da Steam ou Epic
When the game starts, only the chosen controllers are hidden. When it closes, your settings come back.
Cuando empieza el juego, solo se ocultan los mandos elegidos. Al cerrarlo, vuelven tus ajustes.
Wenn das Spiel startet, werden nur die gewählten Controller versteckt. Wenn es endet, gelten wieder deine Einstellungen.
Quando o jogo começa, só os controles escolhidos são ocultados. Ao fechar, suas configurações voltam.
Play
Jugar
Spielen
Jogar
Hides, waits for you to replug the controller if needed, then starts the game
Oculta, espera a que vuelvas a conectar el mando si hace falta y abre el juego
Versteckt, wartet bei Bedarf auf das Wiederanschließen und startet dann das Spiel
Oculta, espera você reconectar o controle se preciso e abre o jogo
Edit
Editar
Bearbeiten
Editar
Delete
Eliminar
Löschen
Excluir
Turn on automatically
Activar automáticamente
Automatisch aktivieren
Ativar automaticamente
Fix
Corregir
Beheben
Corrigir
No profiles yet.
Todavía no hay perfiles.
Noch keine Profile.
Nenhum perfil ainda.
Move the sticks and press the buttons: the drawing follows. If a stick moves by itself, it has drift.
Mueve los joysticks y pulsa los botones: el dibujo los sigue. Si un joystick se mueve solo, tiene drift.
Bewege die Sticks und drücke die Tasten: Die Zeichnung macht mit. Bewegt sich ein Stick von selbst, hat er Drift.
Mova os analógicos e aperte os botões: o desenho acompanha. Se um analógico se mexe sozinho, ele tem drift.
No controller received. Unplug yours, then plug it back in. This works with Xbox and PlayStation controllers, and with the Switch Pro over Bluetooth.
No se recibe ningún mando. Desconecta el tuyo y vuelve a conectarlo. Funciona con mandos Xbox y PlayStation, y con el Switch Pro por Bluetooth.
Kein Controller empfangen. Trenne deinen und schließe ihn wieder an. Das klappt mit Xbox- und PlayStation-Controllern und mit dem Switch Pro über Bluetooth.
Nenhum controle recebido. Desconecte o seu e conecte de novo. Funciona com controles Xbox e PlayStation, e com o Switch Pro por Bluetooth.
Start with Windows, in the notification area
Iniciar con Windows, en el área de notificación
Mit Windows starten, im Infobereich
Iniciar com o Windows, na área de notificação
Keep running in the background when I close the window
Seguir en segundo plano cuando cierro la ventana
Im Hintergrund weiterlaufen, wenn ich das Fenster schließe
Continuar em segundo plano quando eu fechar a janela
Ctrl + Alt + H shortcut to turn hiding on or off
Atajo Ctrl + Alt + H para activar o desactivar la ocultación
Strg + Alt + H schaltet das Verstecken ein oder aus
Atalho Ctrl + Alt + H para ligar ou desligar a ocultação
Profiles and model tracking only work while PadCloak is running, even in the background.
Los perfiles y el seguimiento de modelos solo funcionan con PadCloak abierto, aunque sea en segundo plano.
Profile und Modellverfolgung funktionieren nur, solange PadCloak läuft, auch im Hintergrund.
Os perfis e o acompanhamento de modelos só funcionam com o PadCloak aberto, mesmo em segundo plano.
Desktop shortcut
Acceso directo en el escritorio
Desktop-Verknüpfung
Atalho na área de trabalho
Start menu shortcut
Acceso directo en el menú Inicio
Startmenü-Verknüpfung
Atalho no menu Iniciar
Inverse mode: block only the apps in the list
Modo inverso: bloquear solo las apps de la lista
Umgekehrter Modus: nur die Apps in der Liste blockieren
Modo inverso: bloquear só os apps da lista
Normally, everything is blocked except the apps in the list. In inverse mode, everything is allowed except them.
Normalmente se bloquea todo, salvo las apps de la lista. En modo inverso se permite todo, salvo ellas.
Normalerweise wird alles blockiert, außer den Apps in der Liste. Im umgekehrten Modus ist alles erlaubt, außer ihnen.
Normalmente tudo é bloqueado, exceto os apps da lista. No modo inverso, tudo é permitido, exceto eles.
Backup
Copia de seguridad
Sicherung
Backup
Export…
Exportar…
Exportieren…
Exportar…
Import…
Importar…
Importieren…
Importar…
Go back to the settings from before PadCloak
Volver a los ajustes de antes de PadCloak
Zurück zu den Einstellungen vor PadCloak
Voltar às configurações de antes do PadCloak
Look for new versions at startup
Buscar versiones nuevas al iniciar
Beim Start nach neuen Versionen suchen
Procurar novas versões ao iniciar
PadCloak only asks GitHub for the latest version number. Nothing is installed until you click, and your settings are kept.
PadCloak solo pregunta a GitHub el número de la última versión. No se instala nada hasta que hagas clic, y tus ajustes se conservan.
PadCloak fragt GitHub nur nach der neuesten Versionsnummer. Installiert wird erst nach deinem Klick, und deine Einstellungen bleiben erhalten.
O PadCloak só pergunta ao GitHub o número da última versão. Nada é instalado até você clicar, e suas configurações são mantidas.
Check now
Comprobar ahora
Jetzt prüfen
Verificar agora
Help
Ayuda
Hilfe
Ajuda
Show the guide again
Ver la guía otra vez
Anleitung noch einmal zeigen
Ver o guia de novo
Reporting opens a pre-filled message on GitHub, without your names or games. Nothing is sent until you confirm.
El informe abre un mensaje ya rellenado en GitHub, sin tus nombres ni tus juegos. No se envía nada hasta que lo confirmes.
Beim Melden öffnet sich eine vorausgefüllte Nachricht auf GitHub, ohne deine Namen oder Spiele. Gesendet wird erst, wenn du bestätigst.
O relato abre uma mensagem já preenchida no GitHub, sem seus nomes nem jogos. Nada é enviado até você confirmar.
Start without waiting
Abrir sin esperar
Ohne Warten starten
Abrir sem esperar
A three-step guide to get started. It is also in Settings.
Una guía de tres pasos para empezar. También está en Ajustes.
Eine Anleitung in drei Schritten für den Einstieg. Sie ist auch in den Einstellungen.
Um guia de três passos para começar. Também está em Configurações.
The controller test and drift measurement also work with PlayStation controllers, with no other software, and with the Switch Pro over Bluetooth.
La prueba y la medición del drift también funcionan con mandos PlayStation, sin otro programa, y con el Switch Pro por Bluetooth.
Controller-Test und Drift-Messung klappen auch mit PlayStation-Controllern, ohne andere Software, und mit dem Switch Pro über Bluetooth.
O teste e a medição do drift também funcionam com controles PlayStation, sem outro programa, e com o Switch Pro por Bluetooth.
Controller showing up twice? PadCloak spots DS4Windows, reWASD and others, and offers the right setup in one click.
¿El mando aparece dos veces? PadCloak detecta DS4Windows, reWASD y otros, y propone el ajuste correcto con un clic.
Controller doppelt? PadCloak erkennt DS4Windows, reWASD und andere und bietet die richtige Einstellung mit einem Klick an.
Controle em dobro? O PadCloak detecta DS4Windows, reWASD e outros, e oferece o ajuste certo com um clique.
Drift history shows whether a stick is wearing out over time.
El historial del drift muestra si un joystick se desgasta con el tiempo.
Der Drift-Verlauf zeigt, ob sich ein Stick mit der Zeit abnutzt.
O histórico do drift mostra se um analógico se desgasta com o tempo.
PadCloak also speaks Spanish, German and Portuguese.
PadCloak también habla español, alemán y portugués.
PadCloak spricht jetzt auch Spanisch, Deutsch und Portugiesisch.
O PadCloak também fala espanhol, alemão e português.
“Report a problem” prepares the message for GitHub, with nothing personal in it.
«Informar de un problema» prepara el mensaje para GitHub, sin nada personal.
„Problem melden“ bereitet die Nachricht für GitHub vor, ohne persönliche Daten.
“Relatar um problema” prepara a mensagem para o GitHub, sem nada pessoal.";
}
