using System;
using System.Collections.Generic;
using System.Linq;

namespace PadCloak.Core;

/// <summary>
/// Les langues autres que le français et l'anglais. Par groupes : le texte anglais du code (la clé), puis une ligne par langue, dans l'ordre de Order.
/// {0}, {1}… sont les valeurs du texte anglais, dans son ordre ; \n est un retour à la ligne. Un texte absent s'affiche en anglais.
/// </summary>
public static class Translations
{
    static readonly string[] Order = { "es", "de", "pt", "it", "pl", "ru", "tr" };
    static readonly Dictionary<string, string[]> Table = Load();

    static Dictionary<string, string[]> Load()
    {
        var lines = Data.Replace("\r", "").Split('\n'); var t = new Dictionary<string, string[]>();
        for (int i = 0; i + Order.Length < lines.Length; i += Order.Length + 1)
            t[Line(lines[i])] = lines.Skip(i + 1).Take(Order.Length).Select(Line).ToArray();
        return t;
        static string Line(string s) => s.Replace("\\n", "\n");
    }

    public static IReadOnlyCollection<string> Keys => Table.Keys;
    public static string? Find(string code, string key) => Array.IndexOf(Order, code) is var i and >= 0 && Table.TryGetValue(key, out var v) ? v[i] : null;

    const string Data = @"Unknown device
Dispositivo desconocido
Unbekanntes Gerät
Dispositivo desconhecido
Dispositivo sconosciuto
Nieznane urządzenie
Неизвестное устройство
Bilinmeyen aygıt
HidHide is installed, but only works after a restart. Restart the PC.
HidHide está instalado, pero solo funciona después de reiniciar. Reinicia el PC.
HidHide ist installiert, funktioniert aber erst nach einem Neustart. Starte den PC neu.
O HidHide está instalado, mas só funciona depois de reiniciar. Reinicie o PC.
HidHide è installato, ma funziona solo dopo un riavvio. Riavvia il PC.
HidHide jest zainstalowany, ale działa dopiero po ponownym uruchomieniu. Uruchom komputer ponownie.
HidHide установлен, но заработает только после перезагрузки. Перезагрузи ПК.
HidHide kurulu ama yalnızca yeniden başlattıktan sonra çalışır. Bilgisayarı yeniden başlat.
HidHide is not installed. Click “Install HidHide” at the top of the window, then restart the PC.
HidHide no está instalado. Haz clic en «Instalar HidHide» arriba en la ventana y reinicia el PC.
HidHide ist nicht installiert. Klicke oben im Fenster auf „HidHide installieren“ und starte dann den PC neu.
O HidHide não está instalado. Clique em “Instalar HidHide” no topo da janela e reinicie o PC.
HidHide non è installato. Clicca su «Installa HidHide» in alto nella finestra, poi riavvia il PC.
HidHide nie jest zainstalowany. Kliknij „Zainstaluj HidHide” u góry okna, a potem uruchom komputer ponownie.
HidHide не установлен. Нажми «Установить HidHide» вверху окна и перезагрузи ПК.
HidHide kurulu değil. Pencerenin üstündeki “HidHide'ı kur” düğmesine tıkla, sonra bilgisayarı yeniden başlat.
Another app is using the driver. Close the HidHide window.
Otra app está usando el controlador. Cierra la ventana de HidHide.
Eine andere App benutzt den Treiber. Schließe das HidHide-Fenster.
Outro app está usando o driver. Feche a janela do HidHide.
Un'altra app sta usando il driver. Chiudi la finestra di HidHide.
Inna aplikacja używa sterownika. Zamknij okno HidHide.
Драйвер занят другим приложением. Закрой окно HidHide.
Sürücüyü başka bir uygulama kullanıyor. HidHide penceresini kapat.
The HidHide driver returns an error. Restart the PC. Details: {0}
El controlador HidHide devuelve un error. Reinicia el PC. Detalles: {0}
Der HidHide-Treiber meldet einen Fehler. Starte den PC neu. Details: {0}
O driver HidHide retornou um erro. Reinicie o PC. Detalhes: {0}
Il driver HidHide restituisce un errore. Riavvia il PC. Dettagli: {0}
Sterownik HidHide zgłasza błąd. Uruchom komputer ponownie. Szczegóły: {0}
Драйвер HidHide выдаёт ошибку. Перезагрузи ПК. Подробности: {0}
HidHide sürücüsü hata veriyor. Bilgisayarı yeniden başlat. Ayrıntılar: {0}
The HidHide driver responds.
El controlador HidHide responde.
Der HidHide-Treiber antwortet.
O driver HidHide está respondendo.
Il driver HidHide risponde.
Sterownik HidHide odpowiada.
Драйвер HidHide отвечает.
HidHide sürücüsü yanıt veriyor.
No controller is connected. Plug it in, then check again.
No hay ningún mando conectado. Conéctalo y vuelve a comprobar.
Kein Controller angeschlossen. Schließe ihn an und prüfe erneut.
Nenhum controle conectado. Conecte-o e verifique de novo.
Nessun controller collegato. Collegalo, poi controlla di nuovo.
Żaden kontroler nie jest podłączony. Podłącz go i sprawdź ponownie.
Геймпад не подключён. Подключи его и проверь ещё раз.
Bağlı kol yok. Kolu bağla, sonra tekrar kontrol et.
Hiding is off. Turn “Hiding” back on at the top of the Controllers page.
La ocultación está desactivada. Vuelve a activar «Ocultación» arriba en la página Mandos.
Das Verstecken ist aus. Schalte „Verstecken“ oben auf der Seite Controller wieder ein.
A ocultação está desligada. Ligue “Ocultação” de novo no topo da página Controles.
L'occultamento è disattivato. Riattiva «Nascondi» in alto nella pagina Controller.
Ukrywanie jest wyłączone. Włącz „Ukrywanie” u góry strony Kontrolery.
Скрытие выключено. Включи «Скрытие» вверху страницы «Геймпады».
Gizleme kapalı. Kollar sayfasının üstündeki “Gizleme” anahtarını yeniden aç.
No controller is hidden right now. That is normal outside the game: start it with “Play”.
Ahora mismo no hay ningún mando oculto. Es normal fuera del juego: ábrelo con «Jugar».
Gerade ist kein Controller versteckt. Außerhalb des Spiels ist das normal: Starte es mit „Spielen“.
Nenhum controle está oculto agora. Isso é normal fora do jogo: abra-o com “Jogar”.
Al momento nessun controller è nascosto. Fuori dal gioco è normale: avvialo con «Gioca».
Teraz żaden kontroler nie jest ukryty. Poza grą to normalne: uruchom ją przyciskiem „Graj”.
Сейчас ни один геймпад не скрыт. Вне игры это нормально: запусти её кнопкой «Играть».
Şu anda gizli kol yok. Oyun dışında bu normaldir: oyunu “Oyna” ile başlat.
No controller is hidden. Hide it on the Controllers page.
No hay ningún mando oculto. Ocúltalo en la página Mandos.
Kein Controller ist versteckt. Verstecke ihn auf der Seite Controller.
Nenhum controle está oculto. Oculte-o na página Controles.
Nessun controller è nascosto. Nascondilo nella pagina Controller.
Żaden kontroler nie jest ukryty. Ukryj go na stronie Kontrolery.
Ни один геймпад не скрыт. Скрой его на странице «Геймпады».
Gizli kol yok. Kollar sayfasından gizle.
Unplug “{0}” and plug it back in so the last change takes effect.
Desconecta «{0}» y vuelve a conectarlo para que se aplique el último cambio.
Trenne „{0}“ und schließe ihn wieder an, damit die letzte Änderung gilt.
Desconecte “{0}” e conecte de novo para que a última mudança tenha efeito.
Scollega «{0}» e ricollegalo per applicare l'ultima modifica.
Odłącz „{0}” i podłącz ponownie, aby ostatnia zmiana zadziałała.
Отключи «{0}» и подключи снова, чтобы последнее изменение заработало.
Son değişikliğin geçerli olması için “{0}” bağlantısını kesip yeniden bağla.
“{0}” is hidden.
«{0}» está oculto.
„{0}“ ist versteckt.
“{0}” está oculto.
«{0}» è nascosto.
„{0}” jest ukryty.
Геймпад «{0}» скрыт.
“{0}” gizli.
Inverse mode is on with an empty list, so nothing is blocked. Turn it off in Settings.
El modo inverso está activado con la lista vacía, así que no se bloquea nada. Desactívalo en Ajustes.
Der umgekehrte Modus ist mit leerer Liste aktiv, also wird nichts blockiert. Schalte ihn in den Einstellungen aus.
O modo inverso está ligado com a lista vazia, então nada é bloqueado. Desligue-o em Configurações.
La modalità inversa è attiva con la lista vuota, quindi non viene bloccato nulla. Disattivala nelle Impostazioni.
Tryb odwrotny jest włączony, a lista jest pusta, więc nic nie jest blokowane. Wyłącz go w Ustawieniach.
Обратный режим включён, а список пуст, поэтому ничего не блокируется. Выключи его в настройках.
Ters mod açık ama liste boş, bu yüzden hiçbir şey engellenmiyor. Ayarlar'dan kapat.
Inverse mode is on: only the apps in the list are blocked.
El modo inverso está activado: solo se bloquean las apps de la lista.
Der umgekehrte Modus ist aktiv: Nur die Apps in der Liste werden blockiert.
O modo inverso está ligado: só os apps da lista são bloqueados.
La modalità inversa è attiva: vengono bloccate solo le app della lista.
Tryb odwrotny jest włączony: blokowane są tylko aplikacje z listy.
Обратный режим включён: блокируются только приложения из списка.
Ters mod açık: yalnızca listedeki uygulamalar engellenir.
No game may see your hidden controller. If your game or remapper needs it, add it to Allowed apps.
Ningún juego puede ver tu mando oculto. Si tu juego o tu remapeador lo necesita, añádelo a Apps permitidas.
Kein Spiel darf deinen versteckten Controller sehen. Wenn dein Spiel oder Remapper ihn braucht, füge es zu Erlaubte Apps hinzu.
Nenhum jogo pode ver seu controle oculto. Se o jogo ou o remapeador precisar dele, adicione-o em Apps permitidos.
Nessun gioco può vedere il tuo controller nascosto. Se serve al gioco o al remapper, aggiungilo alle App consentite.
Żadna gra nie widzi ukrytego kontrolera. Jeśli potrzebuje go gra lub remapper, dodaj je do Dozwolonych aplikacji.
Ни одна игра не видит скрытый геймпад. Если он нужен игре или ремапперу, добавь их на странице «Приложения».
Hiçbir oyun gizli kolunu göremez. Oyunun veya remapper'ın buna ihtiyacı varsa İzinli uygulamalar'a ekle.
“{0}” is in the app list, but its file no longer exists. Remove it and add the right one.
«{0}» está en la lista de apps, pero su archivo ya no existe. Quítalo y añade el correcto.
„{0}“ steht in der App-Liste, aber die Datei gibt es nicht mehr. Entferne den Eintrag und füge die richtige hinzu.
“{0}” está na lista de apps, mas o arquivo não existe mais. Remova-o e adicione o correto.
«{0}» è nella lista delle app, ma il file non esiste più. Rimuovilo e aggiungi quello giusto.
„{0}” jest na liście aplikacji, ale plik już nie istnieje. Usuń wpis i dodaj właściwy.
«{0}» есть в списке приложений, но файла больше нет. Удали его и добавь правильный.
“{0}” uygulama listesinde ama dosyası artık yok. Kaldır ve doğrusunu ekle.
The game file for “{0}” was not found. Edit its profile.
No se encontró el archivo del juego «{0}». Edita su perfil.
Die Spieldatei von „{0}“ wurde nicht gefunden. Bearbeite das Profil.
O arquivo do jogo “{0}” não foi encontrado. Edite o perfil dele.
Il file del gioco «{0}» non è stato trovato. Modifica il suo profilo.
Nie znaleziono pliku gry „{0}”. Edytuj jej profil.
Файл игры «{0}» не найден. Измени её профиль.
“{0}” oyununun dosyası bulunamadı. Profilini düzenle.
“{0}” is in the allowed apps, so it sees the hidden controller. If you play with it, that is normal. Otherwise, click “Fix” in Game profiles.
«{0}» está en las apps permitidas, así que ve el mando oculto. Si juegas con él, es normal. Si no, haz clic en «Corregir» en Perfiles de juego.
„{0}“ steht in den erlaubten Apps und sieht deshalb den versteckten Controller. Wenn du damit spielst, ist das normal. Sonst klicke in Spielprofile auf „Beheben“.
“{0}” está nos apps permitidos, então vê o controle oculto. Se você joga com ele, é normal. Senão, clique em “Corrigir” em Perfis de jogo.
«{0}» è tra le app consentite, quindi vede il controller nascosto. Se giochi con quello, è normale. Altrimenti clicca su «Correggi» in Profili di gioco.
„{0}” jest wśród dozwolonych aplikacji, więc widzi ukryty kontroler. Jeśli nim grasz, to normalne. Jeśli nie, kliknij „Napraw” w Profilach gier.
«{0}» есть среди разрешённых приложений, поэтому видит скрытый геймпад. Если ты играешь с ним, это нормально. Если нет, нажми «Исправить» в профилях игр.
“{0}” izinli uygulamalarda, bu yüzden gizli kolu görüyor. Onunla oynuyorsan bu normal. Değilse Oyun profilleri'nde “Düzelt”e tıkla.
“{0}” is running, but its profile is off. Turn it on in Game profiles.
«{0}» está abierto, pero su perfil está desactivado. Actívalo en Perfiles de juego.
„{0}“ läuft, aber das Profil ist aus. Schalte es in Spielprofile ein.
“{0}” está aberto, mas o perfil está desligado. Ligue-o em Perfis de jogo.
«{0}» è aperto, ma il suo profilo è disattivato. Attivalo in Profili di gioco.
„{0}” jest uruchomiona, ale jej profil jest wyłączony. Włącz go w Profilach gier.
«{0}» запущена, но её профиль выключен. Включи его в профилях игр.
“{0}” açık ama profili kapalı. Oyun profilleri'nden aç.
The “{0}” profile is fine.
El perfil «{0}» está bien.
Das Profil „{0}“ ist in Ordnung.
O perfil “{0}” está certo.
Il profilo «{0}» è a posto.
Profil „{0}” jest w porządku.
С профилем «{0}» всё в порядке.
“{0}” profili tamam.
Everything is fine. If the game still sees the controller, close it completely and start it again.
Todo está bien. Si el juego sigue viendo el mando, ciérralo del todo y vuelve a abrirlo.
Alles in Ordnung. Wenn das Spiel den Controller trotzdem sieht, beende es ganz und starte es neu.
Está tudo certo. Se o jogo ainda vir o controle, feche-o por completo e abra de novo.
Va tutto bene. Se il gioco vede ancora il controller, chiudilo del tutto e riavvialo.
Wszystko w porządku. Jeśli gra nadal widzi kontroler, zamknij ją całkowicie i uruchom ponownie.
Всё в порядке. Если игра всё ещё видит геймпад, полностью закрой её и запусти снова.
Her şey yolunda. Oyun kolu hâlâ görüyorsa tamamen kapatıp yeniden başlat.
Try {0} of {1}: move both sticks in a full circle, then let go.
Intento {0} de {1}: haz girar los dos joysticks en un círculo completo y suéltalos.
Versuch {0} von {1}: Drehe beide Sticks einmal ganz im Kreis und lass dann los.
Tentativa {0} de {1}: gire os dois analógicos em um círculo completo e solte.
Prova {0} di {1}: fai fare un giro completo ai due stick, poi lasciali.
Próba {0} z {1}: zatocz obiema gałkami pełne koło i puść je.
Попытка {0} из {1}: сделай обоими стиками полный круг и отпусти.
Deneme {0} / {1}: iki analoğu da tam daire çevir, sonra bırak.
Try {0} of {1}: let go and don't touch the controller…
Intento {0} de {1}: suelta todo y no toques el mando…
Versuch {0} von {1}: Lass los und berühre den Controller nicht…
Tentativa {0} de {1}: solte tudo e não toque no controle…
Prova {0} di {1}: lascia tutto e non toccare il controller…
Próba {0} z {1}: puść i nie dotykaj kontrolera…
Попытка {0} из {1}: отпусти и не трогай геймпад…
Deneme {0} / {1}: bırak ve kola dokunma…
normal
normal
normal
normal
normale
w normie
норма
normal
slight drift
un poco de drift
leichter Drift
um pouco de drift
drift leggero
lekki drift
небольшой дрифт
hafif drift
strong drift
mucho drift
starker Drift
drift forte
drift forte
silny drift
сильный дрифт
güçlü drift
A stick stayed far from the center. If you were holding it, try again. Otherwise, it needs repair.
Un joystick se quedó lejos del centro. Si lo estabas sujetando, repite la prueba. Si no, hay que repararlo.
Ein Stick blieb weit von der Mitte weg. Falls du ihn gehalten hast, versuche es noch einmal. Sonst muss er repariert werden.
Um analógico ficou longe do centro. Se você o estava segurando, tente de novo. Senão, precisa de conserto.
Uno stick è rimasto lontano dal centro. Se lo stavi tenendo, riprova. Altrimenti va riparato.
Jedna gałka została daleko od środka. Jeśli była trzymana, spróbuj ponownie. W przeciwnym razie wymaga naprawy.
Один стик остался далеко от центра. Если ты его держишь, повтори проверку. Если нет, его нужно чинить.
Bir analog merkezden uzakta kaldı. Onu tutuyorsan yeniden dene. Değilse tamir gerekir.
 (before: {0} %)
 (antes: {0} %)
 (vorher: {0} %)
 (antes: {0}%)
 (prima: {0} %)
 (wcześniej: {0} %)
 (раньше: {0} %)
 (önce: %{0})
Left stick: 
Joystick izquierdo: 
Linker Stick: 
Analógico esquerdo: 
Stick sinistro: 
Lewa gałka: 
Левый стик: 
Sol analog: 
Right stick: 
Joystick derecho: 
Rechter Stick: 
Analógico direito: 
Stick destro: 
Prawa gałka: 
Правый стик: 
Sağ analog: 
Suggested dead zone in the game: {0}% (0.{1} if the game counts from 0 to 1).
Zona muerta recomendada en el juego: {0} % (0,{1} si el juego cuenta de 0 a 1).
Empfohlene Totzone im Spiel: {0} % (0,{1}, wenn das Spiel von 0 bis 1 zählt).
Zona morta sugerida no jogo: {0}% (0,{1} se o jogo conta de 0 a 1).
Zona morta consigliata nel gioco: {0}% (0,{1} se il gioco conta da 0 a 1).
Sugerowana martwa strefa w grze: {0}% (0,{1}, jeśli gra liczy od 0 do 1).
Рекомендуемая мёртвая зона в игре: {0} % (0,{1}, если игра считает от 0 до 1).
Oyunda önerilen ölü bölge: %{0} (oyun 0-1 arası sayıyorsa 0,{1}).
Last measured on {0}: left {1}%, right {2}%.
Última medición, el {0}: izquierdo {1} %, derecho {2} %.
Zuletzt gemessen am {0}: links {1} %, rechts {2} %.
Última medição, em {0}: esquerdo {1}%, direito {2}%.
Ultima misura il {0}: sinistro {1}%, destro {2}%.
Ostatni pomiar {0}: lewa {1}%, prawa {2}%.
Последнее измерение {0}: левый {1} %, правый {2} %.
Son ölçüm {0}: sol %{1}, sağ %{2}.
Put the controller down and don't touch it…
Deja el mando quieto y no lo toques…
Lege den Controller hin und berühre ihn nicht…
Deixe o controle parado e não toque nele…
Appoggia il controller e non toccarlo…
Odłóż kontroler i go nie dotykaj…
Положи геймпад и не трогай его…
Kolu bırak ve dokunma…
{0} left. Don't touch the controller and stay on this page.\n
Quedan {0}. No toques el mando y quédate en esta página.\n
Noch {0}. Berühre den Controller nicht und bleibe auf dieser Seite.\n
Faltam {0}. Não toque no controle e fique nesta página.\n
Mancano {0}. Non toccare il controller e resta su questa pagina.\n
Zostało {0}. Nie dotykaj kontrolera i zostań na tej stronie.\n
Осталось {0}. Не трогай геймпад и оставайся на этой странице.\n
Kalan: {0}. Kola dokunma ve bu sayfada kal.\n
Nothing has moved so far.
De momento no se ha movido nada.
Bisher hat sich nichts bewegt.
Nada se moveu até agora.
Per ora non si è mosso nulla.
Na razie nic się nie poruszyło.
Пока ничего не двигалось.
Şimdilik hiçbir şey kıpırdamadı.
1 movement seen.
1 movimiento visto.
1 Bewegung gesehen.
1 movimento visto.
1 movimento visto.
Zauważono 1 ruch.
Замечено 1 движение.
1 hareket görüldü.
{0} movements seen.
{0} movimientos vistos.
{0} Bewegungen gesehen.
{0} movimentos vistos.
{0} movimenti visti.
Zauważone ruchy: {0}.
Замечено движений: {0}.
{0} hareket görüldü.
\nA button was pressed: try again without holding the controller to be sure.
\nSe tocó un botón: repite sin sujetar el mando para estar seguro.
\nEine Taste wurde gedrückt: Wiederhole es, ohne den Controller zu halten, um sicher zu sein.
\nUm botão foi apertado: repita sem segurar o controle para ter certeza.
\nÈ stato premuto un tasto: riprova senza tenere in mano il controller per essere sicuro.
\nNaciśnięto przycisk: dla pewności powtórz bez trzymania kontrolera.
\nБыла нажата кнопка: для уверенности повтори, не держа геймпад в руках.
\nBir düğmeye basıldı: emin olmak için kolu tutmadan yeniden dene.
Nothing moved by itself in {0}.
Nada se movió solo en {0}.
In {0} hat sich nichts von selbst bewegt.
Nada se moveu sozinho em {0}.
Nulla si è mosso da solo in {0}.
Nic nie poruszyło się samo przez {0}.
За {0} ничего не сдвинулось само.
{0} içinde hiçbir şey kendiliğinden kıpırdamadı.
nothing
nada
nichts
nada
niente
nic
ничего
hiç
1 movement
1 movimiento
1 Bewegung
1 movimento
1 movimento
1 ruch
1 движение
1 hareket
{0} movements
{0} movimientos
{0} Bewegungen
{0} movimentos
{0} movimenti
ruchy: {0}
движений: {0}
{0} hareket
, up to {0}%, the first at {1}
, hasta {0} %, el primero a los {1}
, bis zu {0} %, die erste bei {1}
, até {0}%, o primeiro em {1}
, fino a {0}%, il primo a {1}
, do {0}%, pierwszy w {1}
, до {0} %, первое на {1}
, en fazla %{0}, ilki {1} anında
Dead zone to hide them: {0}% (0.{1} if the game counts from 0 to 1).
Zona muerta para taparlos: {0} % (0,{1} si el juego cuenta de 0 a 1).
Totzone, um sie zu verdecken: {0} % (0,{1}, wenn das Spiel von 0 bis 1 zählt).
Zona morta para escondê-los: {0}% (0,{1} se o jogo conta de 0 a 1).
Zona morta per nasconderli: {0}% (0,{1} se il gioco conta da 0 a 1).
Martwa strefa, która je ukryje: {0}% (0,{1}, jeśli gra liczy od 0 do 1).
Мёртвая зона, чтобы их скрыть: {0} % (0,{1}, если игра считает от 0 до 1).
Bunları gizleyecek ölü bölge: %{0} (oyun 0-1 arası sayıyorsa 0,{1}).
That is too strong for a dead zone: the stick needs cleaning or repair.
Es demasiado para una zona muerta: hay que limpiar o reparar el joystick.
Das ist zu stark für eine Totzone: Der Stick muss gereinigt oder repariert werden.
É forte demais para uma zona morta: o analógico precisa de limpeza ou conserto.
È troppo per una zona morta: lo stick va pulito o riparato.
To za dużo na martwą strefę: gałkę trzeba wyczyścić lub naprawić.
Для мёртвой зоны это слишком много: стик нужно почистить или починить.
Bu, ölü bölge için fazla: analog temizlenmeli veya tamir edilmeli.
The driver did not save all the requested settings.
El controlador no guardó todos los ajustes pedidos.
Der Treiber hat nicht alle gewünschten Einstellungen gespeichert.
O driver não salvou todas as configurações pedidas.
Il driver non ha salvato tutte le impostazioni richieste.
Sterownik nie zapisał wszystkich żądanych ustawień.
Драйвер сохранил не все запрошенные настройки.
Sürücü istenen ayarların hepsini kaydetmedi.
This file is not a PadCloak backup.
Este archivo no es una copia de seguridad de PadCloak.
Diese Datei ist keine PadCloak-Sicherung.
Este arquivo não é um backup do PadCloak.
Questo file non è un backup di PadCloak.
Ten plik nie jest kopią zapasową PadCloak.
Этот файл не является резервной копией PadCloak.
Bu dosya bir PadCloak yedeği değil.
PadCloak is installing HidHide. Follow the steps and accept the Windows prompt.
PadCloak está instalando HidHide. Sigue los pasos y acepta el aviso de Windows.
PadCloak installiert HidHide. Folge den Schritten und bestätige die Windows-Abfrage.
O PadCloak está instalando o HidHide. Siga os passos e aceite o aviso do Windows.
PadCloak sta installando HidHide. Segui i passaggi e accetta la richiesta di Windows.
PadCloak instaluje HidHide. Wykonaj kolejne kroki i zaakceptuj monit systemu Windows.
PadCloak устанавливает HidHide. Следуй шагам и подтверди запрос Windows.
PadCloak, HidHide'ı kuruyor. Adımları izle ve Windows'un sorusunu onayla.
HidHide is installed. Restart the PC to finish.
HidHide está instalado. Reinicia el PC para terminar.
HidHide ist installiert. Starte den PC neu, um abzuschließen.
O HidHide está instalado. Reinicie o PC para terminar.
HidHide è installato. Riavvia il PC per finire.
HidHide jest zainstalowany. Uruchom komputer ponownie, aby zakończyć.
HidHide установлен. Перезагрузи ПК, чтобы закончить.
HidHide kuruldu. Bitirmek için bilgisayarı yeniden başlat.
HidHide is not installed. Try again, or use “Download page” in PadCloak.
HidHide no está instalado. Inténtalo de nuevo o usa «Página de descarga» en PadCloak.
HidHide ist nicht installiert. Versuche es erneut oder nutze „Download-Seite“ in PadCloak.
O HidHide não está instalado. Tente de novo ou use “Página de download” no PadCloak.
HidHide non è installato. Riprova, oppure usa «Pagina di download» in PadCloak.
HidHide nie jest zainstalowany. Spróbuj ponownie albo użyj „Strony pobierania” w PadCloak.
HidHide не установлен. Попробуй ещё раз или открой «Страницу загрузки» в PadCloak.
HidHide kurulmadı. Yeniden dene ya da PadCloak'taki “İndirme sayfası”nı kullan.
yes
sí
ja
sim
sì
tak
да
evet
no
no
nein
não
no
nie
нет
hayır
, virtual
, virtual
, virtuell
, virtual
, virtuale
, wirtualny
, виртуальный
, sanal
, hidden
, oculto
, versteckt
, oculto
, nascosto
, ukryty
, скрыт
, gizli
**What isn't working:**\n(write here what you wanted to do and what happens)
**Qué no funciona:**\n(escribe aquí qué querías hacer y qué pasa)
**Was nicht funktioniert:**\n(schreibe hier, was du tun wolltest und was passiert)
**O que não funciona:**\n(escreva aqui o que você queria fazer e o que acontece)
**Cosa non funziona:**\n(scrivi qui cosa volevi fare e cosa succede)
**Co nie działa:**\n(napisz tutaj, co chcesz zrobić i co się dzieje)
**Что не работает:**\n(напиши здесь, что нужно было сделать и что происходит)
**Ne çalışmıyor:**\n(buraya ne yapmak istediğini ve ne olduğunu yaz)
Hiding: {0} · Inverse mode: {1} · Apps: {2} · Profiles: {3}
Ocultación: {0} · Modo inverso: {1} · Apps: {2} · Perfiles: {3}
Verstecken: {0} · Umgekehrter Modus: {1} · Apps: {2} · Profile: {3}
Ocultação: {0} · Modo inverso: {1} · Apps: {2} · Perfis: {3}
Occultamento: {0} · Modalità inversa: {1} · App: {2} · Profili: {3}
Ukrywanie: {0} · Tryb odwrotny: {1} · Aplikacje: {2} · Profile: {3}
Скрытие: {0} · Обратный режим: {1} · Приложения: {2} · Профили: {3}
Gizleme: {0} · Ters mod: {1} · Uygulamalar: {2} · Profiller: {3}
- no controller
- ningún mando
- kein Controller
- nenhum controle
- nessun controller
- brak kontrolera
- нет геймпада
- kol yok
the downloaded file is not the right one.
el archivo descargado no es el correcto.
die heruntergeladene Datei ist nicht die richtige.
o arquivo baixado não é o correto.
il file scaricato non è quello giusto.
pobrany plik nie jest właściwy.
загружен не тот файл.
indirilen dosya doğru dosya değil.
wired
con cable
kabelgebunden
com fio
con cavo
przewodowy
по проводу
kablolu
battery empty
batería vacía
Akku leer
bateria vazia
batteria scarica
bateria pusta
батарея разряжена
pil boş
battery low
batería baja
Akku schwach
bateria fraca
batteria bassa
niski poziom baterii
низкий заряд
pil düşük
battery medium
batería media
Akku mittel
bateria média
batteria media
średni poziom baterii
средний заряд
pil orta
battery full
batería llena
Akku voll
bateria cheia
batteria carica
bateria pełna
батарея заряжена
pil dolu
Cancel
Cancelar
Abbrechen
Cancelar
Annulla
Anuluj
Отмена
İptal
Browse…
Examinar…
Durchsuchen…
Procurar…
Sfoglia…
Przeglądaj…
Обзор…
Gözat…
Games and apps
Juegos y apps
Spiele und Apps
Jogos e apps
Giochi e app
Gry i aplikacje
Игры и приложения
Oyunlar ve uygulamalar
Already open…
Ya abierto…
Schon offen…
Já aberto…
Già aperta…
Już otwarte…
Уже открыто…
Zaten açık…
Remove
Quitar
Entfernen
Remover
Rimuovi
Usuń
Удалить
Kaldır
Remove {0}
Quitar {0}
{0} entfernen
Remover {0}
Rimuovi {0}
Usuń {0}
Удалить {0}
Kaldır: {0}
Choose
Elegir
Auswählen
Escolher
Scegli
Wybierz
Выбрать
Seç
Search
Buscar
Suchen
Pesquisar
Cerca
Szukaj
Поиск
Ara
Searching…
Buscando…
Suche läuft…
Pesquisando…
Ricerca…
Szukanie…
Поиск…
Aranıyor…
Running apps
Apps abiertas
Laufende Apps
Apps abertos
App aperte
Uruchomione aplikacje
Запущенные приложения
Açık uygulamalar
No apps found.
No se encontró ninguna app.
Keine Apps gefunden.
Nenhum app encontrado.
Nessuna app trovata.
Nie znaleziono aplikacji.
Приложения не найдены.
Uygulama bulunamadı.
Which controller shows up twice?
¿Qué mando aparece dos veces?
Welcher Controller erscheint doppelt?
Qual controle aparece duas vezes?
Quale controller appare due volte?
Który kontroler pojawia się dwa razy?
Какой геймпад отображается дважды?
Hangi kol iki kez görünüyor?
My Steam and Epic games
Mis juegos de Steam y Epic
Meine Steam- und Epic-Spiele
Meus jogos da Steam e da Epic
I miei giochi Steam ed Epic
Moje gry ze Steam i Epic
Мои игры Steam и Epic
Steam ve Epic oyunlarım
No games found. Use “New profile” and choose the game's file.
No se encontró ningún juego. Usa «Perfil nuevo» y elige el archivo del juego.
Keine Spiele gefunden. Nutze „Neues Profil“ und wähle die Spieldatei aus.
Nenhum jogo encontrado. Use “Novo perfil” e escolha o arquivo do jogo.
Nessun gioco trovato. Usa «Nuovo profilo» e scegli il file del gioco.
Nie znaleziono gier. Użyj „Nowy profil” i wybierz plik gry.
Игры не найдены. Нажми «Новый профиль» и выбери файл игры.
Oyun bulunamadı. “Yeni profil”i kullan ve oyunun dosyasını seç.
Why isn't it working?
¿Por qué no funciona?
Warum klappt es nicht?
Por que não funciona?
Perché non funziona?
Dlaczego nie działa?
Почему не работает?
Neden çalışmıyor?
Check again
Comprobar otra vez
Erneut prüfen
Verificar de novo
Controlla di nuovo
Sprawdź ponownie
Проверить ещё раз
Yeniden kontrol et
Close
Cerrar
Schließen
Fechar
Chiudi
Zamknij
Закрыть
Kapat
Report a problem
Informar de un problema
Problem melden
Relatar um problema
Segnala un problema
Zgłoś problem
Сообщить о проблеме
Sorun bildir
Checking…
Comprobando…
Wird geprüft…
Verificando…
Controllo…
Sprawdzanie…
Проверка…
Kontrol ediliyor…
Problem
Problema
Problem
Problema
Problema
Problem
Проблема
Sorun
Note
Nota
Hinweis
Observação
Nota
Uwaga
Примечание
Not
Rename
Cambiar nombre
Umbenennen
Renomear
Rinomina
Zmień nazwę
Переименовать
Yeniden adlandır
Save
Guardar
Speichern
Salvar
Salva
Zapisz
Сохранить
Kaydet
Device name
Nombre del dispositivo
Gerätename
Nome do dispositivo
Nome del dispositivo
Nazwa urządzenia
Название устройства
Aygıt adı
Name
Nombre
Name
Nome
Nome
Nazwa
Название
Ad
Leave empty to go back to “{0}”.
Déjalo vacío para volver a «{0}».
Leer lassen, um zu „{0}“ zurückzukehren.
Deixe vazio para voltar a “{0}”.
Lascia vuoto per tornare a «{0}».
Zostaw puste, aby wrócić do „{0}”.
Оставь пустым, чтобы вернуть «{0}».
“{0}” adına dönmek için boş bırak.
Edit profile
Editar perfil
Profil bearbeiten
Editar perfil
Modifica profilo
Edytuj profil
Изменить профиль
Profili düzenle
New profile
Perfil nuevo
Neues Profil
Novo perfil
Nuovo profilo
Nowy profil
Новый профиль
Yeni profil
Profile name
Nombre del perfil
Profilname
Nome do perfil
Nome del profilo
Nazwa profilu
Название профиля
Profil adı
Game file
Archivo del juego
Spieldatei
Arquivo do jogo
File del gioco
Plik gry
Файл игры
Oyun dosyası
Controllers to hide during this game (the others will be visible)
Mandos que se ocultan durante este juego (los demás serán visibles)
Controller, die in diesem Spiel versteckt werden (die anderen bleiben sichtbar)
Controles a ocultar durante este jogo (os outros ficarão visíveis)
Controller da nascondere durante questo gioco (gli altri saranno visibili)
Kontrolery ukrywane podczas tej gry (pozostałe będą widoczne)
Геймпады, которые скрываются в этой игре (остальные будут видны)
Bu oyun sırasında gizlenecek kollar (diğerleri görünür kalır)
 (virtual)
 (virtual)
 (virtuell)
 (virtual)
 (virtuale)
 (wirtualny)
 (виртуальный)
 (sanal)
 (unplugged)
 (desconectado)
 (getrennt)
 (desconectado)
 (scollegato)
 (odłączony)
 (отключён)
 (bağlı değil)
 (unknown to Windows)
 (desconocido para Windows)
 (Windows unbekannt)
 (desconhecido pelo Windows)
 (sconosciuto a Windows)
 (nieznany systemowi Windows)
 (неизвестен Windows)
 (Windows tanımıyor)
No known controllers. Plug one in and try again.
Ningún mando conocido. Conecta uno e inténtalo de nuevo.
Kein bekannter Controller. Schließe einen an und versuche es erneut.
Nenhum controle conhecido. Conecte um e tente de novo.
Nessun controller conosciuto. Collegane uno e riprova.
Brak znanych kontrolerów. Podłącz jeden i spróbuj ponownie.
Известных геймпадов нет. Подключи один и попробуй ещё раз.
Bilinen kol yok. Bir tane bağla ve yeniden dene.
Apps allowed during this game, such as a remapper
Apps permitidas durante este juego, por ejemplo un remapeador
Apps, die in diesem Spiel erlaubt sind, zum Beispiel ein Remapper
Apps permitidos durante este jogo, por exemplo um remapeador
App consentite durante questo gioco, per esempio un remapper
Aplikacje dozwolone podczas tej gry, na przykład remapper
Приложения, разрешённые во время этой игры, например ремаппер
Bu oyun sırasında izin verilen uygulamalar, örneğin bir remapper
Choose the game's .exe file.
Elige el archivo .exe del juego.
Wähle die .exe-Datei des Spiels aus.
Escolha o arquivo .exe do jogo.
Scegli il file .exe del gioco.
Wybierz plik .exe gry.
Выбери файл .exe игры.
Oyunun .exe dosyasını seç.
The game itself is in the allowed apps, so it would see the controller. Remove it from that list.
El propio juego está en las apps permitidas, así que vería el mando. Quítalo de esa lista.
Das Spiel selbst steht in den erlaubten Apps und würde den Controller sehen. Entferne es aus dieser Liste.
O próprio jogo está nos apps permitidos, então veria o controle. Remova-o dessa lista.
Il gioco stesso è tra le app consentite, quindi vedrebbe il controller. Rimuovilo da quella lista.
Sama gra jest wśród dozwolonych aplikacji, więc widziałaby kontroler. Usuń ją z tej listy.
Сама игра есть среди разрешённых приложений и увидела бы геймпад. Удали её из этого списка.
Oyunun kendisi izinli uygulamalarda, bu yüzden kolu görür. Onu o listeden kaldır.
Game
Juego
Spiel
Jogo
Gioco
Gra
Игра
Oyun
Drift history
Historial del drift
Drift-Verlauf
Histórico do drift
Cronologia del drift
Historia driftu
История дрифта
Drift geçmişi
Lower is better. If it climbs over the months, the stick is wearing out.
Cuanto más bajo, mejor. Si sube con los meses, el joystick se está desgastando.
Je niedriger, desto besser. Steigt es über die Monate, nutzt sich der Stick ab.
Quanto mais baixo, melhor. Se subir com os meses, o analógico está se desgastando.
Più è basso, meglio è. Se sale nel corso dei mesi, lo stick si sta consumando.
Im niżej, tym lepiej. Jeśli z miesiąca na miesiąc rośnie, gałka się zużywa.
Чем ниже, тем лучше. Если значение растёт из месяца в месяц, стик изнашивается.
Ne kadar düşükse o kadar iyi. Aylar içinde yükselirse analog aşınıyor demektir.
Measure the drift again in a few weeks: the curve will show up here.
Vuelve a medir el drift dentro de unas semanas: la curva aparecerá aquí.
Miss den Drift in ein paar Wochen noch einmal: Dann erscheint hier die Kurve.
Meça o drift de novo daqui a algumas semanas: a curva vai aparecer aqui.
Misura di nuovo il drift tra qualche settimana: la curva apparirà qui.
Zmierz drift ponownie za kilka tygodni: tutaj pojawi się wykres.
Измерь дрифт ещё раз через несколько недель: здесь появится график.
Drifti birkaç hafta sonra yeniden ölç: grafik burada görünecek.
Date
Fecha
Datum
Data
Data
Data
Дата
Tarih
Left
Izquierdo
Links
Esquerdo
Sinistro
Lewa
Левый
Sol
Right
Derecho
Rechts
Direito
Destro
Prawa
Правый
Sağ
Drift curve, detailed in the list below
Curva del drift, detallada en la lista de abajo
Drift-Kurve, Einzelwerte in der Liste darunter
Curva do drift, detalhada na lista abaixo
Curva del drift, in dettaglio nell'elenco sotto
Wykres driftu, szczegóły na liście poniżej
График дрифта, подробности в списке ниже
Drift grafiği, ayrıntılar aşağıdaki listede
Left stick
Joystick izquierdo
Linker Stick
Analógico esquerdo
Stick sinistro
Lewa gałka
Левый стик
Sol analog
Right stick
Joystick derecho
Rechter Stick
Analógico direito
Stick destro
Prawa gałka
Правый стик
Sağ analog
Getting started
Primeros pasos
Erste Schritte
Primeiros passos
Per iniziare
Pierwsze kroki
Начало работы
Başlarken
Finish
Terminar
Fertig
Concluir
Fine
Gotowe
Готово
Bitir
Later
Más tarde
Später
Mais tarde
Più tardi
Później
Позже
Sonra
Install HidHide
Instalar HidHide
HidHide installieren
Instalar HidHide
Installa HidHide
Zainstaluj HidHide
Установить HidHide
HidHide'ı kur
The small free driver that hides controllers. You install it once and it must stay installed.
El pequeño controlador gratuito que oculta los mandos. Se instala una sola vez y debe quedarse instalado.
Der kleine kostenlose Treiber, der Controller versteckt. Du installierst ihn einmal, und er muss installiert bleiben.
O pequeno driver gratuito que oculta os controles. Você instala uma vez e ele precisa continuar instalado.
Il piccolo driver gratuito che nasconde i controller. Si installa una volta sola e deve restare installato.
Mały darmowy sterownik, który ukrywa kontrolery. Instalujesz go raz i musi pozostać zainstalowany.
Небольшой бесплатный драйвер, который скрывает геймпады. Он ставится один раз и должен оставаться установленным.
Kolları gizleyen küçük ve ücretsiz sürücü. Bir kez kurulur ve kurulu kalmalıdır.
The controller to hide
El mando que quieres ocultar
Der Controller, der versteckt wird
O controle a ocultar
Il controller da nascondere
Kontroler do ukrycia
Какой геймпад скрыть
Gizlenecek kol
Tick the controller that games should no longer see.
Marca el mando que los juegos ya no deben ver.
Hake den Controller an, den Spiele nicht mehr sehen sollen.
Marque o controle que os jogos não devem mais ver.
Seleziona il controller che i giochi non devono più vedere.
Zaznacz kontroler, którego gry nie mają już widzieć.
Отметь геймпад, который игры больше не должны видеть.
Oyunların artık görmemesi gereken kolu işaretle.
Who can still see it?
¿Quién puede seguir viéndolo?
Wer darf ihn noch sehen?
Quem ainda pode vê-lo?
Chi può ancora vederlo?
Kto może go nadal widzieć?
Кто ещё может его видеть?
Onu hâlâ kim görebilir?
Add your remapper (DS4Windows, reWASD…) or the game that should keep this controller. You can leave this empty and do it later.
Añade tu remapeador (DS4Windows, reWASD…) o el juego que debe conservar este mando. Puedes dejarlo vacío y hacerlo más tarde.
Füge deinen Remapper (DS4Windows, reWASD…) oder das Spiel hinzu, das diesen Controller behalten soll. Du kannst das leer lassen und später machen.
Adicione seu remapeador (DS4Windows, reWASD…) ou o jogo que deve manter este controle. Você pode deixar vazio e fazer depois.
Aggiungi il tuo remapper (DS4Windows, reWASD…) o il gioco che deve tenere questo controller. Puoi lasciare vuoto e farlo più tardi.
Dodaj swój remapper (DS4Windows, reWASD…) lub grę, która ma zachować ten kontroler. Możesz zostawić to puste i zrobić później.
Добавь свой ремаппер (DS4Windows, reWASD…) или игру, которой нужен этот геймпад. Можно оставить пустым и сделать это позже.
Remapper'ını (DS4Windows, reWASD…) ya da bu kolu kullanmaya devam edecek oyunu ekle. Boş bırakıp sonra da yapabilirsin.
All good, it is installed and working.
Todo bien, está instalado y funciona.
Alles gut, er ist installiert und läuft.
Tudo certo, está instalado e funcionando.
Tutto bene, è installato e funziona.
Wszystko gra: jest zainstalowany i działa.
Всё хорошо: он установлен и работает.
Her şey yolunda, kurulu ve çalışıyor.
Installed. Restart the PC, then open PadCloak again: this guide is also in Settings.
Instalado. Reinicia el PC y vuelve a abrir PadCloak: esta guía también está en Ajustes.
Installiert. Starte den PC neu und öffne PadCloak wieder: Diese Anleitung findest du auch in den Einstellungen.
Instalado. Reinicie o PC e abra o PadCloak de novo: este guia também está em Configurações.
Installato. Riavvia il PC, poi riapri PadCloak: questa guida è anche nelle Impostazioni.
Zainstalowany. Uruchom komputer ponownie i otwórz PadCloak: ten przewodnik jest też w Ustawieniach.
Установлен. Перезагрузи ПК и снова открой PadCloak: это руководство есть и в настройках.
Kuruldu. Bilgisayarı yeniden başlat, sonra PadCloak'u yeniden aç: bu kılavuz Ayarlar'da da var.
It is not installed yet.
Todavía no está instalado.
Er ist noch nicht installiert.
Ainda não está instalado.
Non è ancora installato.
Nie jest jeszcze zainstalowany.
Он ещё не установлен.
Henüz kurulu değil.
It is busy. Close the HidHide window.
Está ocupado. Cierra la ventana de HidHide.
Er ist belegt. Schließe das HidHide-Fenster.
Está ocupado. Feche a janela do HidHide.
È occupato. Chiudi la finestra di HidHide.
Jest zajęty. Zamknij okno HidHide.
Он занят. Закрой окно HidHide.
Meşgul. HidHide penceresini kapat.
Plug in your controller: it will show up here.
Conecta tu mando: aparecerá aquí.
Schließe deinen Controller an: Er erscheint dann hier.
Conecte seu controle: ele vai aparecer aqui.
Collega il controller: apparirà qui.
Podłącz kontroler: pojawi się tutaj.
Подключи геймпад: он появится здесь.
Kolunu bağla: burada görünecek.
Three steps and you're ready.
Tres pasos y listo.
Drei Schritte, und du bist startklar.
Três passos e pronto.
Tre passaggi e sei pronto.
Trzy kroki i gotowe.
Три шага, и всё готово.
Üç adım ve hazırsın.
Vibrate
Vibrar
Vibrieren
Vibrar
Vibrazione
Wibracje
Вибрация
Titret
Vibrate controller {0}
Hacer vibrar el mando {0}
Controller {0} vibrieren lassen
Vibrar o controle {0}
Fai vibrare il controller {0}
Uruchom wibracje kontrolera {0}
Включить вибрацию геймпада {0}
{0} numaralı kolu titret
Watch for 5 min
Vigilar 5 min
5 Min. beobachten
Observar por 5 min
Osserva per 5 min
Obserwuj 5 min
Следить 5 мин
5 dk izle
History
Historial
Verlauf
Histórico
Cronologia
Historia
История
Geçmiş
With this connection, stick positions are approximate, so drift can't be measured.
Con esta conexión, la posición de los joysticks es aproximada, así que no se puede medir el drift.
Bei dieser Verbindung sind die Stick-Positionen nur ungefähr, daher lässt sich der Drift nicht messen.
Com esta conexão, a posição dos analógicos é aproximada, então não dá para medir o drift.
Con questa connessione la posizione degli stick è approssimativa, quindi il drift non si può misurare.
Przy tym połączeniu położenie gałek jest przybliżone, więc nie da się zmierzyć driftu.
При таком подключении положение стиков приблизительное, поэтому измерить дрифт нельзя.
Bu bağlantıda analog konumları yaklaşıktır, bu yüzden drift ölçülemez.
Stop
Parar
Stopp
Parar
Ferma
Zatrzymaj
Остановить
Durdur
Measure drift
Medir el drift
Drift messen
Medir o drift
Misura il drift
Zmierz drift
Измерить дрифт
Drifti ölç
Open PadCloak
Abrir PadCloak
PadCloak öffnen
Abrir o PadCloak
Apri PadCloak
Otwórz PadCloak
Открыть PadCloak
PadCloak'u aç
Hiding on
Ocultación activada
Verstecken aktiv
Ocultação ligada
Occultamento attivo
Ukrywanie włączone
Скрытие включено
Gizleme açık
Quit
Salir
Beenden
Sair
Esci
Zakończ
Выход
Çıkış
PadCloak: profile {0}
PadCloak: perfil {0}
PadCloak: Profil {0}
PadCloak: perfil {0}
PadCloak: profilo {0}
PadCloak: profil {0}
PadCloak: профиль {0}
PadCloak: {0} profili
PadCloak: hiding on
PadCloak: ocultación activada
PadCloak: Verstecken an
PadCloak: ocultação ligada
PadCloak: occultamento attivo
PadCloak: ukrywanie włączone
PadCloak: скрытие включено
PadCloak: gizleme açık
PadCloak: hiding off
PadCloak: ocultación desactivada
PadCloak: Verstecken aus
PadCloak: ocultação desligada
PadCloak: occultamento disattivato
PadCloak: ukrywanie wyłączone
PadCloak: скрытие выключено
PadCloak: gizleme kapalı
PadCloak can't write its settings to:\n{0}\n\nMove PadCloak.exe to a folder you can write to.
PadCloak no puede guardar sus ajustes en:\n{0}\n\nMueve PadCloak.exe a una carpeta donde puedas escribir.
PadCloak kann seine Einstellungen hier nicht speichern:\n{0}\n\nVerschiebe PadCloak.exe in einen Ordner, in den du schreiben darfst.
O PadCloak não consegue salvar as configurações em:\n{0}\n\nMova o PadCloak.exe para uma pasta em que você possa gravar.
PadCloak non può salvare le impostazioni in:\n{0}\n\nSposta PadCloak.exe in una cartella in cui puoi scrivere.
PadCloak nie może zapisać ustawień w:\n{0}\n\nPrzenieś PadCloak.exe do folderu, w którym możesz zapisywać.
PadCloak не может сохранить настройки в:\n{0}\n\nПеремести PadCloak.exe в папку, доступную для записи.
PadCloak ayarlarını buraya yazamıyor:\n{0}\n\nPadCloak.exe dosyasını yazabildiğin bir klasöre taşı.
Error: 
Error: 
Fehler: 
Erro: 
Errore: 
Błąd: 
Ошибка: 
Hata: 
Hidden
Oculto
Versteckt
Oculto
Nascosto
Ukryty
Скрыт
Gizli
For this to work, turn the controller off and on again, or unplug it and plug it back in.
Para que funcione, apaga el mando y vuelve a encenderlo, o desconéctalo y conéctalo de nuevo.
Damit es klappt, schalte den Controller aus und wieder ein, oder trenne ihn und schließe ihn wieder an.
Para funcionar, desligue o controle e ligue de novo, ou desconecte e conecte outra vez.
Perché funzioni, spegni e riaccendi il controller, oppure scollegalo e ricollegalo.
Aby to zadziałało, wyłącz i włącz kontroler albo odłącz go i podłącz ponownie.
Чтобы это заработало, выключи и включи геймпад или отключи его и подключи снова.
Çalışması için kolu kapatıp aç ya da bağlantısını kesip yeniden bağla.
Rename {0}
Cambiar nombre de {0}
{0} umbenennen
Renomear {0}
Rinomina {0}
Zmień nazwę: {0}
Переименовать {0}
Yeniden adlandır: {0}
Hide {0}
Ocultar {0}
{0} verstecken
Ocultar {0}
Nascondi {0}
Ukryj {0}
Скрыть {0}
Gizle: {0}
Turn {0} on automatically
Activar {0} automáticamente
{0} automatisch aktivieren
Ativar {0} automaticamente
Attiva {0} automaticamente
Włączaj automatycznie: {0}
Включать автоматически: {0}
Otomatik aç: {0}
Hiding is on.
Ocultación activada.
Verstecken ist an.
Ocultação ligada.
Occultamento attivato.
Ukrywanie włączone.
Скрытие включено.
Gizleme açıldı.
Hiding is off.
Ocultación desactivada.
Verstecken ist aus.
Ocultação desligada.
Occultamento disattivato.
Ukrywanie wyłączone.
Скрытие выключено.
Gizleme kapatıldı.
 For this to work, unplug your controller and plug it back in.
 Para que funcione, desconecta el mando y vuelve a conectarlo.
 Damit es klappt, trenne den Controller und schließe ihn wieder an.
 Para funcionar, desconecte o controle e conecte de novo.
 Perché funzioni, scollega il controller e ricollegalo.
 Aby to zadziałało, odłącz kontroler i podłącz go ponownie.
 Чтобы это заработало, отключи геймпад и подключи снова.
 Çalışması için kolun bağlantısını kesip yeniden bağla.
Change not applied: the driver is busy. Close the HidHide window and try again.
Cambio no aplicado: el controlador está ocupado. Cierra la ventana de HidHide e inténtalo de nuevo.
Änderung nicht übernommen: Der Treiber ist belegt. Schließe das HidHide-Fenster und versuche es erneut.
Mudança não aplicada: o driver está ocupado. Feche a janela do HidHide e tente de novo.
Modifica non applicata: il driver è occupato. Chiudi la finestra di HidHide e riprova.
Zmiana niezastosowana: sterownik jest zajęty. Zamknij okno HidHide i spróbuj ponownie.
Изменение не применено: драйвер занят. Закрой окно HidHide и попробуй ещё раз.
Değişiklik uygulanmadı: sürücü meşgul. HidHide penceresini kapatıp yeniden dene.
Change not applied: the HidHide driver was not found.
Cambio no aplicado: no se encontró el controlador HidHide.
Änderung nicht übernommen: Der HidHide-Treiber wurde nicht gefunden.
Mudança não aplicada: o driver HidHide não foi encontrado.
Modifica non applicata: il driver HidHide non è stato trovato.
Zmiana niezastosowana: nie znaleziono sterownika HidHide.
Изменение не применено: драйвер HidHide не найден.
Değişiklik uygulanmadı: HidHide sürücüsü bulunamadı.
Change not applied. 
Cambio no aplicado. 
Änderung nicht übernommen. 
Mudança não aplicada. 
Modifica non applicata. 
Zmiana niezastosowana. 
Изменение не применено. 
Değişiklik uygulanmadı. 
battery {0}%
batería {0} %
Akku {0} %
bateria {0}%
batteria {0}%
bateria {0}%
заряд {0} %
pil %{0}
Xbox controller
Mando Xbox
Xbox Controller
Controle Xbox
Controller Xbox
Kontroler Xbox
Геймпад Xbox
Xbox kolu
PadCloak {0} is installed. See “What's new” for details.
PadCloak {0} está instalado. Todo se explica en «Novedades».
PadCloak {0} ist installiert. Mehr dazu unter „Neuigkeiten“.
O PadCloak {0} está instalado. Veja tudo em “Novidades”.
PadCloak {0} è installato. Trovi i dettagli in «Novità».
PadCloak {0} jest zainstalowany. Szczegóły znajdziesz w „Nowościach”.
PadCloak {0} установлен. Подробности в разделе «Что нового».
PadCloak {0} kuruldu. Ayrıntılar “Yenilikler”de.
Driver settings are unavailable right now.
Los ajustes del controlador no están disponibles por ahora.
Die Treibereinstellungen sind gerade nicht verfügbar.
As configurações do driver não estão disponíveis agora.
Le impostazioni del driver non sono disponibili al momento.
Ustawienia sterownika są chwilowo niedostępne.
Настройки драйвера сейчас недоступны.
Sürücü ayarları şu anda kullanılamıyor.
Active profile: {0}
Perfil activo: {0}
Aktives Profil: {0}
Perfil ativo: {0}
Profilo attivo: {0}
Aktywny profil: {0}
Активный профиль: {0}
Etkin profil: {0}
Hiding is off: games see everything.
La ocultación está desactivada: los juegos lo ven todo.
Verstecken ist aus: Spiele sehen alles.
A ocultação está desligada: os jogos veem tudo.
L'occultamento è disattivato: i giochi vedono tutto.
Ukrywanie jest wyłączone: gry widzą wszystko.
Скрытие выключено: игры видят всё.
Gizleme kapalı: oyunlar her şeyi görüyor.
No connected controller is hidden.
Ningún mando conectado está oculto.
Kein angeschlossener Controller ist versteckt.
Nenhum controle conectado está oculto.
Nessun controller collegato è nascosto.
Żaden podłączony kontroler nie jest ukryty.
Ни один подключённый геймпад не скрыт.
Bağlı kolların hiçbiri gizli değil.
1 controller hidden from games.
1 mando oculto a los juegos.
1 Controller vor Spielen versteckt.
1 controle oculto dos jogos.
1 controller nascosto ai giochi.
1 kontroler ukryty przed grami.
1 геймпад скрыт от игр.
1 kol oyunlardan gizli.
{0} controllers hidden from games.
{0} mandos ocultos a los juegos.
{0} Controller vor Spielen versteckt.
{0} controles ocultos dos jogos.
{0} controller nascosti ai giochi.
Kontrolery ukryte przed grami: {0}.
Скрыто от игр геймпадов: {0}.
{0} kol oyunlardan gizli.
Blocked apps
Apps bloqueadas
Blockierte Apps
Apps bloqueados
App bloccate
Zablokowane aplikacje
Заблокированные приложения
Engelli uygulamalar
Allowed apps
Apps permitidas
Erlaubte Apps
Apps permitidos
App consentite
Dozwolone aplikacje
Приложения
İzinli uygulamalar
Inverse mode: only these apps can't see hidden controllers.
Modo inverso: solo estas apps no ven los mandos ocultos.
Umgekehrter Modus: Nur diese Apps sehen versteckte Controller nicht.
Modo inverso: só estes apps não veem os controles ocultos.
Modalità inversa: solo queste app non vedono i controller nascosti.
Tryb odwrotny: tylko te aplikacje nie widzą ukrytych kontrolerów.
Обратный режим: только эти приложения не видят скрытые геймпады.
Ters mod: gizli kolları yalnızca bu uygulamalar göremez.
These apps can see hidden controllers. Add your remapper (DS4Windows, reWASD…) or a game that needs direct access.
Estas apps ven los mandos ocultos. Añade aquí tu remapeador (DS4Windows, reWASD…) o un juego que necesite acceso directo.
Diese Apps sehen versteckte Controller. Füge deinen Remapper (DS4Windows, reWASD…) oder ein Spiel hinzu, das direkten Zugriff braucht.
Estes apps veem os controles ocultos. Adicione seu remapeador (DS4Windows, reWASD…) ou um jogo que precise de acesso direto.
Queste app vedono i controller nascosti. Aggiungi il tuo remapper (DS4Windows, reWASD…) o un gioco che ha bisogno dell'accesso diretto.
Te aplikacje widzą ukryte kontrolery. Dodaj swój remapper (DS4Windows, reWASD…) lub grę, która potrzebuje bezpośredniego dostępu.
Эти приложения видят скрытые геймпады. Добавь свой ремаппер (DS4Windows, reWASD…) или игру, которой нужен прямой доступ.
Bu uygulamalar gizli kolları görür. Remapper'ını (DS4Windows, reWASD…) ya da doğrudan erişim gereken bir oyunu ekle.
This game is in the allowed apps, so it still sees hidden controllers.
Este juego está en las apps permitidas, así que sigue viendo los mandos ocultos.
Dieses Spiel steht in den erlaubten Apps und sieht versteckte Controller deshalb trotzdem.
Este jogo está nos apps permitidos, então ainda vê os controles ocultos.
Questo gioco è tra le app consentite, quindi vede comunque i controller nascosti.
Ta gra jest wśród dozwolonych aplikacji, więc nadal widzi ukryte kontrolery.
Эта игра есть среди разрешённых приложений, поэтому всё равно видит скрытые геймпады.
Bu oyun izinli uygulamalarda, bu yüzden gizli kolları yine de görüyor.
Active
Activo
Aktiv
Ativo
Attivo
Aktywny
Активен
Etkin
Game file not found.
No se encontró el archivo del juego.
Spieldatei nicht gefunden.
Arquivo do jogo não encontrado.
File del gioco non trovato.
Nie znaleziono pliku gry.
Файл игры не найден.
Oyun dosyası bulunamadı.
No controllers hidden
Ningún mando oculto
Kein Controller versteckt
Nenhum controle oculto
Nessun controller nascosto
Brak ukrytych kontrolerów
Нет скрытых геймпадов
Gizlenen kol yok
Hides: 
Oculta: 
Versteckt: 
Oculta: 
Nasconde: 
Ukrywa: 
Скрывает: 
Gizler: 
  ·  Allows: 
  ·  Permite: 
  ·  Erlaubt: 
  ·  Permite: 
  ·  Consente: 
  ·  Zezwala: 
  ·  Разрешает: 
  ·  İzin verir: 
{0} creates a copy of your controller, but the real one is still visible: {1}. A game may therefore see two. PadCloak can hide the real one from everything except {2}.
{0} crea una copia de tu mando, pero el real sigue visible: {1}. Por eso un juego puede ver dos. PadCloak puede ocultar el real a todos, menos a {2}.
{0} erstellt eine Kopie deines Controllers, aber der echte ist noch sichtbar: {1}. Ein Spiel sieht dann vielleicht zwei. PadCloak kann den echten vor allen außer {2} verstecken.
O {0} cria uma cópia do seu controle, mas o verdadeiro ainda está visível: {1}. Por isso um jogo pode ver dois. O PadCloak pode ocultar o verdadeiro de todos, menos do {2}.
{0} crea una copia del tuo controller, ma quello vero è ancora visibile: {1}. Un gioco può quindi vederne due. PadCloak può nascondere quello vero a tutti, tranne che a {2}.
{0} tworzy kopię Twojego kontrolera, ale prawdziwy jest nadal widoczny: {1}. Gra może więc widzieć dwa. PadCloak może ukryć prawdziwy przed wszystkimi oprócz {2}.
{0} создаёт копию геймпада, но настоящий всё ещё виден: {1}. Поэтому игра может видеть два. PadCloak может скрыть настоящий от всех, кроме {2}.
{0} kolunun bir kopyasını oluşturuyor ama gerçeği hâlâ görünüyor: {1}. Bu yüzden oyun iki kol görebilir. PadCloak gerçeğini {2} dışında herkesten gizleyebilir.
PadCloak {0} is available.
PadCloak {0} está disponible.
PadCloak {0} ist verfügbar.
O PadCloak {0} está disponível.
PadCloak {0} è disponibile.
Dostępny jest PadCloak {0}.
Доступна версия PadCloak {0}.
PadCloak {0} çıktı.
Dark theme
Tema oscuro
Dunkles Design
Tema escuro
Tema scuro
Ciemny motyw
Тёмная тема
Koyu tema
Light theme
Tema claro
Helles Design
Tema claro
Tema chiaro
Jasny motyw
Светлая тема
Açık tema
Each shortcut is a tiny file: desktop on {0}, Start menu on {1}.
Cada acceso directo es un archivo muy pequeño: escritorio en {0}, menú Inicio en {1}.
Jede Verknüpfung ist eine winzige Datei: Desktop auf {0}, Startmenü auf {1}.
Cada atalho é um arquivo bem pequeno: área de trabalho em {0}, menu Iniciar em {1}.
Ogni collegamento è un file minuscolo: desktop su {0}, menu Start su {1}.
Każdy skrót to malutki plik: pulpit na {0}, menu Start na {1}.
Каждый ярлык — крошечный файл: рабочий стол на {0}, меню «Пуск» на {1}.
Her kısayol küçücük bir dosyadır: masaüstü {0}, Başlat menüsü {1}.
Clean up {0} old device(s)
Limpiar {0} dispositivo(s) antiguo(s)
{0} alte(s) Gerät(e) aufräumen
Limpar {0} dispositivo(s) antigo(s)
Pulisci {0} dispositivo/i vecchio/i
Usuń stare urządzenia: {0}
Убрать старые устройства: {0}
Eski aygıtları temizle: {0}
Installing HidHide
Instalando HidHide
HidHide wird installiert
Instalando o HidHide
Installazione di HidHide
Instalowanie HidHide
Установка HidHide
HidHide kuruluyor
Follow the steps in the windows that open. Save your work: the PC will need a restart at the end.
Sigue los pasos en las ventanas que se abren. Guarda tu trabajo: habrá que reiniciar el PC al final.
Folge den Schritten in den Fenstern, die sich öffnen. Speichere deine Arbeit: Am Ende muss der PC neu gestartet werden.
Siga os passos nas janelas que se abrirem. Salve seu trabalho: será preciso reiniciar o PC no final.
Segui i passaggi nelle finestre che si aprono. Salva il tuo lavoro: alla fine il PC andrà riavviato.
Wykonaj kroki w otwartych oknach. Zapisz swoją pracę: na końcu trzeba będzie uruchomić komputer ponownie.
Следуй шагам в открывшихся окнах. Сохрани свою работу: в конце нужно будет перезагрузить ПК.
Açılan pencerelerdeki adımları izle. İşini kaydet: sonunda bilgisayarın yeniden başlatılması gerekecek.
Restart the PC to finish
Reinicia el PC para terminar
PC neu starten, um abzuschließen
Reinicie o PC para terminar
Riavvia il PC per finire
Uruchom komputer ponownie, aby zakończyć
Перезагрузи ПК, чтобы закончить
Bitirmek için bilgisayarı yeniden başlat
HidHide is installed, but it only starts working after a restart. If this message comes back afterwards, reinstall it.
HidHide está instalado, pero solo empieza a funcionar después de reiniciar. Si este mensaje vuelve a salir, reinstálalo.
HidHide ist installiert, läuft aber erst nach einem Neustart. Wenn diese Meldung danach wiederkommt, installiere es neu.
O HidHide está instalado, mas só começa a funcionar depois de reiniciar. Se esta mensagem voltar, reinstale-o.
HidHide è installato, ma inizia a funzionare solo dopo un riavvio. Se questo messaggio torna dopo, reinstallalo.
HidHide jest zainstalowany, ale zaczyna działać dopiero po ponownym uruchomieniu. Jeśli ten komunikat wróci, zainstaluj go ponownie.
HidHide установлен, но начнёт работать только после перезагрузки. Если это сообщение появится снова, переустанови его.
HidHide kurulu ama ancak yeniden başlattıktan sonra çalışır. Bu mesaj sonra yine çıkarsa yeniden kur.
HidHide is missing
Falta HidHide
HidHide fehlt
Falta o HidHide
Manca HidHide
Brakuje HidHide
Не хватает HidHide
HidHide eksik
HidHide is the small free driver that hides controllers. Without it, PadCloak can't hide anything. Install it once, restart the PC, and keep it: you won't need to open its app.
HidHide es el pequeño controlador gratuito que oculta los mandos. Sin él, PadCloak no puede ocultar nada. Instálalo una sola vez, reinicia el PC y consérvalo: no tendrás que abrir su app.
HidHide ist der kleine kostenlose Treiber, der Controller versteckt. Ohne ihn kann PadCloak nichts verstecken. Installiere ihn einmal, starte den PC neu und behalte ihn: Seine App musst du nicht öffnen.
O HidHide é o pequeno driver gratuito que oculta os controles. Sem ele, o PadCloak não consegue ocultar nada. Instale uma vez, reinicie o PC e mantenha-o: você não precisará abrir o app dele.
HidHide è il piccolo driver gratuito che nasconde i controller. Senza, PadCloak non può nascondere nulla. Installalo una volta sola, riavvia il PC e tienilo: non dovrai aprire la sua app.
HidHide to mały darmowy sterownik, który ukrywa kontrolery. Bez niego PadCloak nic nie ukryje. Zainstaluj go raz, uruchom komputer ponownie i zostaw: nie musisz otwierać jego aplikacji.
HidHide — небольшой бесплатный драйвер, который скрывает геймпады. Без него PadCloak ничего не может скрыть. Установи его один раз, перезагрузи ПК и не удаляй: открывать его приложение не понадобится.
HidHide, kolları gizleyen küçük ve ücretsiz sürücüdür. O olmadan PadCloak hiçbir şeyi gizleyemez. Bir kez kur, bilgisayarı yeniden başlat ve kaldırma: onun uygulamasını açman gerekmeyecek.
Another app is using the driver, probably the HidHide window. Close it and PadCloak will carry on by itself.
Otra app está usando el controlador, seguramente la ventana de HidHide. Ciérrala y PadCloak seguirá solo.
Eine andere App benutzt den Treiber, wahrscheinlich das HidHide-Fenster. Schließe es, dann macht PadCloak von selbst weiter.
Outro app está usando o driver, provavelmente a janela do HidHide. Feche-a e o PadCloak continua sozinho.
Un'altra app sta usando il driver, probabilmente la finestra di HidHide. Chiudila e PadCloak riprenderà da solo.
Inna aplikacja używa sterownika, zapewne okno HidHide. Zamknij je, a PadCloak sam wznowi działanie.
Драйвер занят другим приложением, скорее всего окном HidHide. Закрой его, и PadCloak продолжит сам.
Sürücüyü başka bir uygulama kullanıyor, büyük olasılıkla HidHide penceresi. Kapat, PadCloak kendiliğinden devam eder.
The HidHide driver returned an error: 
El controlador HidHide devolvió un error: 
Der HidHide-Treiber hat einen Fehler gemeldet: 
O driver HidHide retornou um erro: 
Il driver HidHide ha restituito un errore: 
Sterownik HidHide zgłosił błąd: 
Драйвер HidHide вернул ошибку: 
HidHide sürücüsü bir hata verdi: 
Demo mode: nothing is really hidden.
Modo demo: no se oculta nada de verdad.
Demo-Modus: Es wird nichts wirklich versteckt.
Modo demo: nada é ocultado de verdade.
Modalità demo: nulla viene nascosto davvero.
Tryb demo: nic nie jest naprawdę ukrywane.
Демо-режим: на самом деле ничего не скрывается.
Demo modu: hiçbir şey gerçekten gizlenmez.
Reinstall HidHide
Reinstalar HidHide
HidHide neu installieren
Reinstalar HidHide
Reinstalla HidHide
Zainstaluj HidHide ponownie
Переустановить HidHide
HidHide'ı yeniden kur
Installed. Keep it: it is what hides the controllers, and PadCloak doesn't work without it. You don't need to open its app. Free driver by Nefarius Software Solutions.
Instalado. Consérvalo: es lo que oculta los mandos y PadCloak no funciona sin él. No necesitas abrir su app. Controlador gratuito de Nefarius Software Solutions.
Installiert. Behalte ihn: Er versteckt die Controller, und PadCloak funktioniert nicht ohne ihn. Seine App musst du nicht öffnen. Kostenloser Treiber von Nefarius Software Solutions.
Instalado. Mantenha-o: é ele que oculta os controles, e o PadCloak não funciona sem ele. Você não precisa abrir o app dele. Driver gratuito da Nefarius Software Solutions.
Installato. Tienilo: è lui che nasconde i controller, e PadCloak non funziona senza. Non serve aprire la sua app. Driver gratuito di Nefarius Software Solutions.
Zainstalowany. Zostaw go: to on ukrywa kontrolery, a PadCloak bez niego nie działa. Nie musisz otwierać jego aplikacji. Darmowy sterownik firmy Nefarius Software Solutions.
Установлен. Не удаляй его: именно он скрывает геймпады, и без него PadCloak не работает. Открывать его приложение не нужно. Бесплатный драйвер от Nefarius Software Solutions.
Kurulu. Kaldırma: kolları gizleyen odur ve PadCloak onsuz çalışmaz. Uygulamasını açman gerekmez. Nefarius Software Solutions'ın ücretsiz sürücüsü.
Installed, waiting for a PC restart.
Instalado, falta reiniciar el PC.
Installiert, der PC muss noch neu gestartet werden.
Instalado, falta reiniciar o PC.
Installato, in attesa di un riavvio del PC.
Zainstalowany, czeka na ponowne uruchomienie komputera.
Установлен, ожидается перезагрузка ПК.
Kurulu, bilgisayarın yeniden başlatılması bekleniyor.
Not installed. Click “Install HidHide” at the top of the window.
No está instalado. Haz clic en «Instalar HidHide» arriba en la ventana.
Nicht installiert. Klicke oben im Fenster auf „HidHide installieren“.
Não está instalado. Clique em “Instalar HidHide” no topo da janela.
Non installato. Clicca su «Installa HidHide» in alto nella finestra.
Niezainstalowany. Kliknij „Zainstaluj HidHide” u góry okna.
Не установлен. Нажми «Установить HidHide» вверху окна.
Kurulu değil. Pencerenin üstündeki “HidHide'ı kur” düğmesine tıkla.
Unplugged. Will be hidden when plugged in.
Desconectado. Se ocultará al conectarlo.
Getrennt. Wird beim Anschließen versteckt.
Desconectado. Será ocultado quando for conectado.
Scollegato. Sarà nascosto quando lo colleghi.
Odłączony. Zostanie ukryty po podłączeniu.
Отключён. Будет скрыт при подключении.
Bağlı değil. Bağlanınca gizlenecek.
Unplugged
Desconectado
Getrennt
Desconectado
Scollegato
Odłączony
Отключён
Bağlı değil
Unknown state: the driver is not responding
Estado desconocido: el controlador no responde
Status unbekannt: Der Treiber antwortet nicht
Estado desconhecido: o driver não responde
Stato sconosciuto: il driver non risponde
Stan nieznany: sterownik nie odpowiada
Состояние неизвестно: драйвер не отвечает
Durum bilinmiyor: sürücü yanıt vermiyor
Paused: hiding is off
En pausa: la ocultación está desactivada
Pausiert: Verstecken ist aus
Em pausa: a ocultação está desligada
In pausa: l'occultamento è disattivato
Wstrzymane: ukrywanie jest wyłączone
На паузе: скрытие выключено
Duraklatıldı: gizleme kapalı
Hidden (demo)
Oculto (demo)
Versteckt (Demo)
Oculto (demo)
Nascosto (demo)
Ukryty (demo)
Скрыт (демо)
Gizli (demo)
Hidden from the apps in the list
Oculto a las apps de la lista
Vor den Apps in der Liste versteckt
Oculto dos apps da lista
Nascosto alle app della lista
Ukryty przed aplikacjami z listy
Скрыт от приложений из списка
Listedeki uygulamalardan gizli
Hidden from games
Oculto a los juegos
Vor Spielen versteckt
Oculto dos jogos
Nascosto ai giochi
Ukryty przed grami
Скрыт от игр
Oyunlardan gizli
Visible to all games
Visible para todos los juegos
Für alle Spiele sichtbar
Visível para todos os jogos
Visibile a tutti i giochi
Widoczny dla wszystkich gier
Виден всем играм
Tüm oyunlara görünür
  ·  Battery {0}%
  ·  Batería {0} %
  ·  Akku {0} %
  ·  Bateria {0}%
  ·  Batteria {0}%
  ·  Bateria {0}%
  ·  Заряд {0} %
  ·  Pil %{0}
“{0}” is not a controller. Its special keys or software may stop working while it is hidden. Hide it anyway?
«{0}» no es un mando. Sus teclas especiales o su software pueden dejar de funcionar mientras esté oculto. ¿Ocultarlo de todos modos?
„{0}“ ist kein Controller. Sondertasten oder Software funktionieren vielleicht nicht, solange das Gerät versteckt ist. Trotzdem verstecken?
“{0}” não é um controle. As teclas especiais ou o software dele podem parar de funcionar enquanto estiver oculto. Ocultar mesmo assim?
«{0}» non è un controller. I suoi tasti speciali o il suo software potrebbero non funzionare finché è nascosto. Nasconderlo comunque?
„{0}” nie jest kontrolerem. Dopóki jest ukryte, jego specjalne klawisze lub oprogramowanie mogą nie działać. Ukryć mimo to?
«{0}» — не геймпад. Пока устройство скрыто, его особые клавиши или программа могут не работать. Всё равно скрыть?
“{0}” bir kol değil. Gizliyken özel tuşları veya yazılımı çalışmayabilir. Yine de gizlensin mi?
For this to work, reconnect the controller as shown in orange. If the game is open, restart it too.
Para que funcione, vuelve a conectar el mando como se indica en naranja. Si el juego está abierto, reinícialo también.
Damit es klappt, schließe den Controller neu an, wie in Orange angezeigt. Wenn das Spiel offen ist, starte es auch neu.
Para funcionar, reconecte o controle como indicado em laranja. Se o jogo estiver aberto, reinicie-o também.
Perché funzioni, ricollega il controller come indicato in arancione. Se il gioco è aperto, riavvia anche quello.
Aby to zadziałało, podłącz kontroler ponownie, jak pokazano na pomarańczowo. Jeśli gra jest otwarta, też uruchom ją ponownie.
Чтобы это заработало, переподключи геймпад, как указано оранжевым. Если игра открыта, перезапусти и её.
Çalışması için kolu turuncu yazıdaki gibi yeniden bağla. Oyun açıksa onu da yeniden başlat.
Couldn't add (not found or on the network): {0}
No se pudo añadir (no encontrado o en la red): {0}
Hinzufügen nicht möglich (nicht gefunden oder im Netzwerk): {0}
Não foi possível adicionar (não encontrado ou na rede): {0}
Impossibile aggiungere (non trovato o in rete): {0}
Nie można dodać (nie znaleziono lub w sieci): {0}
Не удалось добавить (не найдено или в сети): {0}
Eklenemedi (bulunamadı ya da ağda): {0}
Read the message on the GitHub page before you send it: it will be public. You need a GitHub account, which is free.
Lee el mensaje en la página de GitHub antes de enviarlo: será público. Necesitas una cuenta de GitHub, que es gratis.
Lies die Nachricht auf der GitHub-Seite, bevor du sie abschickst: Sie ist öffentlich. Du brauchst ein kostenloses GitHub-Konto.
Leia a mensagem na página do GitHub antes de enviar: ela será pública. Você precisa de uma conta no GitHub, que é grátis.
Rileggi il messaggio sulla pagina GitHub prima di inviarlo: sarà pubblico. Serve un account GitHub, che è gratuito.
Przeczytaj wiadomość na stronie GitHub przed wysłaniem: będzie publiczna. Potrzebujesz konta GitHub, jest darmowe.
Прочитай сообщение на странице GitHub перед отправкой: оно будет публичным. Нужен аккаунт GitHub, он бесплатный.
Göndermeden önce GitHub sayfasındaki mesajı oku: herkese açık olacak. Ücretsiz bir GitHub hesabı gerekir.
Couldn't add (not found or on the network): 
No se pudo añadir (no encontrado o en la red): 
Hinzufügen nicht möglich (nicht gefunden oder im Netzwerk): 
Não foi possível adicionar (não encontrado ou na rede): 
Impossibile aggiungere (non trovato o in rete): 
Nie można dodać (nie znaleziono lub w sieci): 
Не удалось добавить (не найдено или в сети): 
Eklenemedi (bulunamadı ya da ağda): 
Drop an .exe file (not a shortcut).
Suelta aquí un archivo .exe (no un acceso directo).
Ziehe eine .exe-Datei hierher (keine Verknüpfung).
Solte um arquivo .exe (não um atalho).
Trascina un file .exe (non un collegamento).
Upuść plik .exe (nie skrót).
Перетащи файл .exe (не ярлык).
Bir .exe dosyası bırak (kısayol değil).
Remove “{0}” from the allowed apps?\n\nThe game will no longer see: {1}. You will need another controller or a remapper to play.
¿Quitar «{0}» de las apps permitidas?\n\nEl juego dejará de ver: {1}. Necesitarás otro mando o un remapeador para jugar.
„{0}“ aus den erlaubten Apps entfernen?\n\nDas Spiel sieht dann nicht mehr: {1}. Zum Spielen brauchst du einen anderen Controller oder einen Remapper.
Remover “{0}” dos apps permitidos?\n\nO jogo não verá mais: {1}. Você precisará de outro controle ou de um remapeador para jogar.
Rimuovere «{0}» dalle app consentite?\n\nIl gioco non vedrà più: {1}. Per giocare ti servirà un altro controller o un remapper.
Usunąć „{0}” z dozwolonych aplikacji?\n\nGra nie będzie już widzieć: {1}. Do gry potrzebny będzie inny kontroler lub remapper.
Удалить «{0}» из разрешённых приложений?\n\nИгра больше не увидит: {1}. Для игры понадобится другой геймпад или ремаппер.
“{0}” izinli uygulamalardan kaldırılsın mı?\n\nOyun artık şunu görmeyecek: {1}. Oynamak için başka bir kol veya remapper gerekecek.
Delete the profile “{0}”?
¿Eliminar el perfil «{0}»?
Profil „{0}“ löschen?
Excluir o perfil “{0}”?
Eliminare il profilo «{0}»?
Usunąć profil „{0}”?
Удалить профиль «{0}»?
“{0}” profili silinsin mi?
“{0}” is starting.
«{0}» se está abriendo.
„{0}“ startet gerade.
“{0}” está abrindo.
«{0}» si sta avviando.
„{0}” się uruchamia.
«{0}» запускается.
“{0}” başlıyor.
“{0}” is already open. Unplug {1}, plug it back in, and restart the game.
«{0}» ya está abierto. Desconecta {1}, vuelve a conectarlo y reinicia el juego.
„{0}“ läuft bereits. Trenne {1}, schließe ihn wieder an und starte das Spiel neu.
“{0}” já está aberto. Desconecte {1}, conecte de novo e reinicie o jogo.
«{0}» è già aperto. Scollega {1}, ricollegalo e riavvia il gioco.
„{0}” jest już otwarta. Odłącz {1}, podłącz ponownie i uruchom grę jeszcze raz.
«{0}» уже запущена. Отключи {1}, подключи снова и перезапусти игру.
“{0}” zaten açık. {1} bağlantısını kes, yeniden bağla ve oyunu yeniden başlat.
“{0}” is already open.
«{0}» ya está abierto.
„{0}“ läuft bereits.
“{0}” já está aberto.
«{0}» è già aperto.
„{0}” jest już otwarta.
«{0}» уже запущена.
“{0}” zaten açık.
The game didn't start: 
El juego no se abrió: 
Das Spiel ist nicht gestartet: 
O jogo não abriu: 
Il gioco non si è avviato: 
Gra się nie uruchomiła: 
Игра не запустилась: 
Oyun başlamadı: 
Unplug {0}, then plug it back into the same port. “{1}” will start by itself.
Desconecta {0} y vuelve a conectarlo en el mismo puerto. «{1}» se abrirá solo.
Trenne {0} und schließe ihn am selben Anschluss wieder an. „{1}“ startet dann von selbst.
Desconecte {0} e conecte de novo na mesma porta. “{1}” vai abrir sozinho.
Scollega {0}, poi ricollegalo alla stessa porta. «{1}» si avvierà da solo.
Odłącz {0} i podłącz ponownie do tego samego portu. „{1}” uruchomi się sama.
Отключи {0} и подключи снова в тот же порт. «{1}» запустится сама.
{0} bağlantısını kes, sonra aynı porta yeniden bağla. “{1}” kendiliğinden başlayacak.
All good: “{0}” is plugged back in and visible to games.
Listo: «{0}» está conectado de nuevo y visible para los juegos.
Alles gut: „{0}“ ist wieder angeschlossen und für Spiele sichtbar.
Pronto: “{0}” foi reconectado e está visível para os jogos.
Tutto bene: «{0}» è di nuovo collegato e visibile ai giochi.
Gotowe: „{0}” jest znów podłączony i widoczny dla gier.
Готово: «{0}» снова подключён и виден играм.
Tamam: “{0}” yeniden bağlandı ve oyunlara görünüyor.
All good: “{0}” is plugged back in and hidden from games.
Listo: «{0}» está conectado de nuevo y oculto a los juegos.
Alles gut: „{0}“ ist wieder angeschlossen und vor Spielen versteckt.
Pronto: “{0}” foi reconectado e está oculto dos jogos.
Tutto bene: «{0}» è di nuovo collegato e nascosto ai giochi.
Gotowe: „{0}” jest znów podłączony i ukryty przed grami.
Готово: «{0}» снова подключён и скрыт от игр.
Tamam: “{0}” yeniden bağlandı ve oyunlardan gizli.
All good: “{0}” is plugged back in and the change is applied.
Listo: «{0}» está conectado de nuevo y el cambio se ha aplicado.
Alles gut: „{0}“ ist wieder angeschlossen und die Änderung gilt.
Pronto: “{0}” foi reconectado e a mudança foi aplicada.
Tutto bene: «{0}» è di nuovo collegato e la modifica è applicata.
Gotowe: „{0}” jest znów podłączony, a zmiana działa.
Готово: «{0}» снова подключён, изменение применено.
Tamam: “{0}” yeniden bağlandı ve değişiklik uygulandı.
“{0}” was not started.
No se abrió «{0}».
„{0}“ wurde nicht gestartet.
“{0}” não foi aberto.
«{0}» non è stato avviato.
„{0}” nie została uruchomiona.
Запуск «{0}» отменён.
“{0}” başlatılmadı.
You already have the latest version.
Ya tienes la última versión.
Du hast schon die neueste Version.
Você já tem a versão mais recente.
Hai già l'ultima versione.
Masz już najnowszą wersję.
У тебя уже последняя версия.
Zaten en son sürümü kullanıyorsun.
Couldn't check. Look at your Internet connection and try again later.
No se pudo comprobar. Revisa tu conexión a Internet e inténtalo más tarde.
Prüfung nicht möglich. Sieh nach deiner Internetverbindung und versuche es später noch einmal.
Não foi possível verificar. Confira sua conexão com a Internet e tente mais tarde.
Impossibile controllare. Verifica la connessione a Internet e riprova più tardi.
Nie udało się sprawdzić. Sprawdź połączenie z Internetem i spróbuj później.
Не удалось проверить. Посмотри, есть ли Интернет, и попробуй позже.
Kontrol edilemedi. İnternet bağlantına bak ve daha sonra yeniden dene.
Downloading… PadCloak will restart by itself.
Descargando… PadCloak se reiniciará solo.
Wird heruntergeladen… PadCloak startet von selbst neu.
Baixando… O PadCloak vai reiniciar sozinho.
Download in corso… PadCloak si riavvierà da solo.
Pobieranie… PadCloak uruchomi się ponownie sam.
Загрузка… PadCloak перезапустится сам.
İndiriliyor… PadCloak kendiliğinden yeniden başlayacak.
Couldn't update, your version is unchanged: 
No se pudo actualizar, tu versión no ha cambiado: 
Update nicht möglich, deine Version ist unverändert: 
Não foi possível atualizar, sua versão não mudou: 
Impossibile aggiornare, la tua versione non è cambiata: 
Nie udało się zaktualizować, Twoja wersja się nie zmieniła: 
Не удалось обновить, твоя версия не изменилась: 
Güncellenemedi, sürümün değişmedi: 
Shortcut not changed: 
Acceso directo sin cambios: 
Verknüpfung nicht geändert: 
Atalho não alterado: 
Collegamento non modificato: 
Skrót niezmieniony: 
Ярлык не изменён: 
Kısayol değiştirilmedi: 
Ctrl + Alt + H is already used by another app.
Otra app ya usa Ctrl + Alt + H.
Strg + Alt + H wird schon von einer anderen App benutzt.
Ctrl + Alt + H já é usado por outro app.
Ctrl + Alt + H è già usato da un'altra app.
Ctrl + Alt + H jest już używany przez inną aplikację.
Ctrl + Alt + H уже занято другим приложением.
Ctrl + Alt + H zaten başka bir uygulama tarafından kullanılıyor.
Put the driver back as it was when PadCloak first ran?
¿Dejar el controlador como estaba cuando se abrió PadCloak por primera vez?
Den Treiber so zurücksetzen, wie er beim ersten Start von PadCloak war?
Deixar o driver como estava quando o PadCloak foi aberto pela primeira vez?
Rimettere il driver com'era al primo avvio di PadCloak?
Przywrócić sterownik do stanu z pierwszego uruchomienia PadCloak?
Вернуть драйвер к состоянию при первом запуске PadCloak?
Sürücü, PadCloak'un ilk açıldığı zamanki haline döndürülsün mü?
PadCloak backup
Copia de seguridad de PadCloak
PadCloak-Sicherung
Backup do PadCloak
Backup di PadCloak
Kopia zapasowa PadCloak
Резервная копия PadCloak
PadCloak yedeği
Backup saved.
Copia guardada.
Sicherung gespeichert.
Backup salvo.
Backup salvato.
Kopia zapisana.
Копия сохранена.
Yedek kaydedildi.
Replace your current settings and profiles with the ones in this file?
¿Sustituir tus ajustes y perfiles actuales por los de este archivo?
Deine aktuellen Einstellungen und Profile durch die aus dieser Datei ersetzen?
Substituir suas configurações e perfis atuais pelos deste arquivo?
Sostituire le impostazioni e i profili attuali con quelli di questo file?
Zastąpić obecne ustawienia i profile tymi z tego pliku?
Заменить текущие настройки и профили данными из этого файла?
Şimdiki ayarların ve profillerin bu dosyadakilerle değiştirilsin mi?
Backup imported.
Copia importada.
Sicherung importiert.
Backup importado.
Backup importato.
Kopia zaimportowana.
Копия загружена.
Yedek içe aktarıldı.
Windows doesn't have the automatic install tool. Get the .exe file from the page that opens.
Windows no tiene la herramienta de instalación automática. Descarga el archivo .exe en la página que se abre.
Windows hat das automatische Installationswerkzeug nicht. Lade die .exe-Datei von der Seite, die sich öffnet.
O Windows não tem a ferramenta de instalação automática. Baixe o arquivo .exe na página que se abrir.
Windows non ha lo strumento di installazione automatica. Prendi il file .exe dalla pagina che si apre.
Windows nie ma narzędzia do automatycznej instalacji. Pobierz plik .exe ze strony, która się otworzy.
В Windows нет средства автоматической установки. Скачай файл .exe со страницы, которая откроется.
Windows'ta otomatik kurulum aracı yok. Açılan sayfadan .exe dosyasını indir.
The installation didn't start: 
La instalación no empezó: 
Die Installation ist nicht gestartet: 
A instalação não começou: 
L'installazione non è partita: 
Instalacja się nie rozpoczęła: 
Установка не началась: 
Kurulum başlamadı: 
PadCloak keeps running here. Right-click the icon to quit.
PadCloak sigue aquí. Haz clic derecho en el icono para salir.
PadCloak läuft hier weiter. Rechtsklick auf das Symbol zum Beenden.
O PadCloak continua aqui. Clique com o botão direito no ícone para sair.
PadCloak continua qui. Clic destro sull'icona per uscire.
PadCloak działa dalej tutaj. Kliknij ikonę prawym przyciskiem, aby zakończyć.
PadCloak продолжает работать здесь. Чтобы выйти, нажми на значок правой кнопкой.
PadCloak burada çalışmaya devam ediyor. Çıkmak için simgeye sağ tıkla.
Undo last change
Deshacer el último cambio
Letzte Änderung rückgängig
Desfazer a última mudança
Annulla l'ultima modifica
Cofnij ostatnią zmianę
Отменить изменение
Son değişikliği geri al
Change language
Cambiar idioma
Sprache ändern
Mudar idioma
Cambia lingua
Zmień język
Сменить язык
Dili değiştir
Controllers
Mandos
Controller
Controles
Controller
Kontrolery
Геймпады
Kollar
Game profiles
Perfiles de juego
Spielprofile
Perfis de jogo
Profili di gioco
Profile gier
Профили игр
Oyun profilleri
Controller test
Prueba de mandos
Controller-Test
Teste de controles
Test dei controller
Test kontrolerów
Проверка геймпадов
Kol testi
What's new
Novedades
Neuigkeiten
Novidades
Novità
Nowości
Что нового
Yenilikler
Settings
Ajustes
Einstellungen
Configurações
Impostazioni
Ustawienia
Настройки
Ayarlar
Update
Actualizar
Aktualisieren
Atualizar
Aggiorna
Aktualizuj
Обновить
Güncelle
Download page
Página de descarga
Download-Seite
Página de download
Pagina di download
Strona pobierania
Страница загрузки
İndirme sayfası
Hiding
Ocultación
Verstecken
Ocultação
Nascondi
Ukrywanie
Скрытие
Gizleme
Your controller may show up twice
Puede que tu mando aparezca dos veces
Dein Controller erscheint vielleicht doppelt
Seu controle pode aparecer duas vezes
Il tuo controller potrebbe apparire due volte
Twój kontroler może być widoczny dwa razy
Геймпад может отображаться дважды
Kolun iki kez görünüyor olabilir
Fix it now
Arreglarlo ahora
Jetzt beheben
Resolver agora
Risolvi ora
Napraw teraz
Исправить сейчас
Şimdi düzelt
Don't suggest again
No volver a sugerir
Nicht mehr vorschlagen
Não sugerir de novo
Non proporlo più
Nie proponuj więcej
Больше не предлагать
Bir daha önerme
Also hide this model on another port
Ocultar también este modelo en otro puerto
Dieses Modell auch an anderen Anschlüssen verstecken
Ocultar também este modelo em outra porta
Nascondi questo modello anche su un'altra porta
Ukrywaj ten model także na innym porcie
Скрывать эту модель и на другом порту
Bu modeli başka portta da gizle
Also show other devices (keyboard, headset…) and unplugged controllers
Mostrar también otros dispositivos (teclado, auriculares…) y mandos desconectados
Auch andere Geräte (Tastatur, Headset…) und getrennte Controller zeigen
Mostrar também outros dispositivos (teclado, headset…) e controles desconectados
Mostra anche gli altri dispositivi (tastiera, cuffie…) e i controller scollegati
Pokaż też inne urządzenia (klawiatura, słuchawki…) i odłączone kontrolery
Показать и другие устройства (клавиатура, гарнитура…) и отключённые геймпады
Diğer aygıtları (klavye, kulaklık…) ve bağlı olmayan kolları da göster
Pick a running app
Elegir una app abierta
Laufende App wählen
Escolher um app aberto
Scegli un'app aperta
Wybierz uruchomioną aplikację
Выбрать запущенное
Açık uygulama seç
File not found: the app was moved or deleted.
Archivo no encontrado: la app se movió o se eliminó.
Datei nicht gefunden: Die App wurde verschoben oder gelöscht.
Arquivo não encontrado: o app foi movido ou excluído.
File non trovato: l'app è stata spostata o eliminata.
Nie znaleziono pliku: aplikację przeniesiono lub usunięto.
Файл не найден: приложение перемещено или удалено.
Dosya bulunamadı: uygulama taşınmış veya silinmiş.
Always allowed, so the controller test works.
Siempre permitida, para que funcione la prueba de mandos.
Immer erlaubt, damit der Controller-Test funktioniert.
Sempre permitido, para que o teste de controles funcione.
Sempre consentita, così il test dei controller funziona.
Zawsze dozwolony, aby test kontrolerów działał.
Всегда разрешено, чтобы работала проверка геймпадов.
Kol testi çalışsın diye her zaman izinli.
No apps yet. You can also drop an .exe onto this window.
Todavía no hay apps. También puedes soltar un .exe en esta ventana.
Noch keine Apps. Du kannst auch eine .exe in dieses Fenster ziehen.
Nenhum app ainda. Você também pode soltar um .exe nesta janela.
Ancora nessuna app. Puoi anche trascinare un .exe in questa finestra.
Brak aplikacji. Możesz też upuścić plik .exe w tym oknie.
Приложений пока нет. Можно перетащить .exe в это окно.
Henüz uygulama yok. Bu pencereye bir .exe de bırakabilirsin.
Pick a Steam or Epic game
Elegir un juego de Steam o Epic
Steam- oder Epic-Spiel wählen
Escolher um jogo da Steam ou Epic
Scegli un gioco Steam o Epic
Wybierz grę ze Steam lub Epic
Игра из Steam или Epic
Steam veya Epic oyunu seç
When the game starts, only the chosen controllers are hidden. When it closes, your settings come back.
Cuando empieza el juego, solo se ocultan los mandos elegidos. Al cerrarlo, vuelven tus ajustes.
Wenn das Spiel startet, werden nur die gewählten Controller versteckt. Wenn es endet, gelten wieder deine Einstellungen.
Quando o jogo começa, só os controles escolhidos são ocultados. Ao fechar, suas configurações voltam.
All'avvio del gioco vengono nascosti solo i controller scelti. Quando si chiude, tornano le tue impostazioni.
Gdy gra się uruchamia, ukrywane są tylko wybrane kontrolery. Po jej zamknięciu wracają Twoje ustawienia.
Когда игра запускается, скрываются только выбранные геймпады. Когда она закрывается, твои настройки возвращаются.
Oyun başlayınca yalnızca seçilen kollar gizlenir. Kapanınca ayarların geri gelir.
Play
Jugar
Spielen
Jogar
Gioca
Graj
Играть
Oyna
Hides, waits for you to replug the controller if needed, then starts the game
Oculta, espera a que vuelvas a conectar el mando si hace falta y abre el juego
Versteckt, wartet bei Bedarf auf das Wiederanschließen und startet dann das Spiel
Oculta, espera você reconectar o controle se preciso e abre o jogo
Nasconde, aspetta che ricolleghi il controller se serve, poi avvia il gioco
Ukrywa, w razie potrzeby czeka na ponowne podłączenie kontrolera, a potem uruchamia grę
Скрывает, при необходимости ждёт переподключения геймпада и запускает игру
Gizler, gerekirse kolu yeniden bağlamanı bekler, sonra oyunu başlatır
Edit
Editar
Bearbeiten
Editar
Modifica
Edytuj
Изменить
Düzenle
Delete
Eliminar
Löschen
Excluir
Elimina
Usuń
Удалить
Sil
Turn on automatically
Activar automáticamente
Automatisch aktivieren
Ativar automaticamente
Attivazione automatica
Włączaj automatycznie
Включать автоматически
Otomatik aç
Fix
Corregir
Beheben
Corrigir
Correggi
Napraw
Исправить
Düzelt
No profiles yet.
Todavía no hay perfiles.
Noch keine Profile.
Nenhum perfil ainda.
Ancora nessun profilo.
Brak profili.
Профилей пока нет.
Henüz profil yok.
Move the sticks and press the buttons: the drawing follows. If a stick moves by itself, it has drift.
Mueve los joysticks y pulsa los botones: el dibujo los sigue. Si un joystick se mueve solo, tiene drift.
Bewege die Sticks und drücke die Tasten: Die Zeichnung macht mit. Bewegt sich ein Stick von selbst, hat er Drift.
Mova os analógicos e aperte os botões: o desenho acompanha. Se um analógico se mexe sozinho, ele tem drift.
Muovi gli stick e premi i tasti: il disegno ti segue. Se uno stick si muove da solo, ha del drift.
Ruszaj gałkami i naciskaj przyciski: rysunek to pokaże. Jeśli gałka rusza się sama, ma drift.
Двигай стики и нажимай кнопки: рисунок повторяет. Если стик движется сам, у него дрифт.
Analogları oynat ve düğmelere bas: çizim seni takip eder. Bir analog kendiliğinden oynuyorsa drift vardır.
No controller received. Unplug yours, then plug it back in. This works with Xbox and PlayStation controllers, and with the Switch Pro over Bluetooth.
No se recibe ningún mando. Desconecta el tuyo y vuelve a conectarlo. Funciona con mandos Xbox y PlayStation, y con el Switch Pro por Bluetooth.
Kein Controller empfangen. Trenne deinen und schließe ihn wieder an. Das klappt mit Xbox- und PlayStation-Controllern und mit dem Switch Pro über Bluetooth.
Nenhum controle recebido. Desconecte o seu e conecte de novo. Funciona com controles Xbox e PlayStation, e com o Switch Pro por Bluetooth.
Nessun controller ricevuto. Scollega il tuo e ricollegalo. Funziona con i controller Xbox e PlayStation, e con lo Switch Pro via Bluetooth.
Brak sygnału z kontrolera. Odłącz go i podłącz ponownie. Działa z kontrolerami Xbox i PlayStation oraz ze Switch Pro przez Bluetooth.
Геймпад не найден. Отключи его и подключи снова. Работает с геймпадами Xbox и PlayStation, а также со Switch Pro по Bluetooth.
Kol algılanmadı. Kolunun bağlantısını kesip yeniden bağla. Xbox ve PlayStation kollarıyla, Bluetooth üzerinden Switch Pro ile çalışır.
Start with Windows, in the notification area
Iniciar con Windows, en el área de notificación
Mit Windows starten, im Infobereich
Iniciar com o Windows, na área de notificação
Avvia con Windows, nell'area di notifica
Uruchamiaj z systemem Windows, w obszarze powiadomień
Запускать вместе с Windows, в области уведомлений
Windows ile birlikte bildirim alanında başlat
Keep running in the background when I close the window
Seguir en segundo plano cuando cierro la ventana
Im Hintergrund weiterlaufen, wenn ich das Fenster schließe
Continuar em segundo plano quando eu fechar a janela
Continua in background quando chiudo la finestra
Działaj w tle po zamknięciu okna
Работать в фоне, когда я закрываю окно
Pencereyi kapatınca arka planda çalışmaya devam et
Ctrl + Alt + H shortcut to turn hiding on or off
Atajo Ctrl + Alt + H para activar o desactivar la ocultación
Strg + Alt + H schaltet das Verstecken ein oder aus
Atalho Ctrl + Alt + H para ligar ou desligar a ocultação
Scorciatoia Ctrl + Alt + H per attivare o disattivare l'occultamento
Skrót Ctrl + Alt + H włącza lub wyłącza ukrywanie
Ctrl + Alt + H включает и выключает скрытие
Ctrl + Alt + H kısayolu gizlemeyi açar veya kapatır
Profiles and model tracking only work while PadCloak is running, even in the background.
Los perfiles y el seguimiento de modelos solo funcionan con PadCloak abierto, aunque sea en segundo plano.
Profile und Modellverfolgung funktionieren nur, solange PadCloak läuft, auch im Hintergrund.
Os perfis e o acompanhamento de modelos só funcionam com o PadCloak aberto, mesmo em segundo plano.
I profili e il controllo dei modelli funzionano solo con PadCloak aperto, anche in background.
Profile i śledzenie modeli działają tylko przy uruchomionym PadCloak, także w tle.
Профили и отслеживание моделей работают, только пока PadCloak запущен, даже в фоне.
Profiller ve model takibi yalnızca PadCloak açıkken çalışır, arka planda olsa bile.
Desktop shortcut
Acceso directo en el escritorio
Desktop-Verknüpfung
Atalho na área de trabalho
Collegamento sul desktop
Skrót na pulpicie
Ярлык на рабочем столе
Masaüstü kısayolu
Start menu shortcut
Acceso directo en el menú Inicio
Startmenü-Verknüpfung
Atalho no menu Iniciar
Collegamento nel menu Start
Skrót w menu Start
Ярлык в меню «Пуск»
Başlat menüsü kısayolu
Inverse mode: block only the apps in the list
Modo inverso: bloquear solo las apps de la lista
Umgekehrter Modus: nur die Apps in der Liste blockieren
Modo inverso: bloquear só os apps da lista
Modalità inversa: blocca solo le app della lista
Tryb odwrotny: blokuj tylko aplikacje z listy
Обратный режим: блокировать только приложения из списка
Ters mod: yalnızca listedeki uygulamaları engelle
Normally, everything is blocked except the apps in the list. In inverse mode, everything is allowed except them.
Normalmente se bloquea todo, salvo las apps de la lista. En modo inverso se permite todo, salvo ellas.
Normalerweise wird alles blockiert, außer den Apps in der Liste. Im umgekehrten Modus ist alles erlaubt, außer ihnen.
Normalmente tudo é bloqueado, exceto os apps da lista. No modo inverso, tudo é permitido, exceto eles.
Di norma è tutto bloccato tranne le app della lista. In modalità inversa è tutto consentito tranne quelle.
Zwykle blokowane jest wszystko oprócz aplikacji z listy. W trybie odwrotnym dozwolone jest wszystko oprócz nich.
Обычно блокируется всё, кроме приложений из списка. В обратном режиме разрешено всё, кроме них.
Normalde listedekiler dışında her şey engellenir. Ters modda onlar dışında her şeye izin verilir.
Backup
Copia de seguridad
Sicherung
Backup
Backup
Kopia zapasowa
Резервная копия
Yedek
Export…
Exportar…
Exportieren…
Exportar…
Esporta…
Eksportuj…
Экспорт…
Dışa aktar…
Import…
Importar…
Importieren…
Importar…
Importa…
Importuj…
Импорт…
İçe aktar…
Go back to the settings from before PadCloak
Volver a los ajustes de antes de PadCloak
Zurück zu den Einstellungen vor PadCloak
Voltar às configurações de antes do PadCloak
Torna alle impostazioni di prima di PadCloak
Wróć do ustawień sprzed PadCloak
Вернуть настройки до PadCloak
PadCloak'tan önceki ayarlara dön
Look for new versions at startup
Buscar versiones nuevas al iniciar
Beim Start nach neuen Versionen suchen
Procurar novas versões ao iniciar
Cerca nuove versioni all'avvio
Szukaj nowych wersji przy uruchamianiu
Искать новые версии при запуске
Açılışta yeni sürüm ara
PadCloak only asks GitHub for the latest version number. Nothing is installed until you click, and your settings are kept.
PadCloak solo pregunta a GitHub el número de la última versión. No se instala nada hasta que hagas clic, y tus ajustes se conservan.
PadCloak fragt GitHub nur nach der neuesten Versionsnummer. Installiert wird erst nach deinem Klick, und deine Einstellungen bleiben erhalten.
O PadCloak só pergunta ao GitHub o número da última versão. Nada é instalado até você clicar, e suas configurações são mantidas.
PadCloak chiede a GitHub solo il numero dell'ultima versione. Non si installa nulla finché non clicchi, e le tue impostazioni restano.
PadCloak pyta GitHub tylko o numer najnowszej wersji. Nic się nie instaluje bez Twojego kliknięcia, a ustawienia zostają.
PadCloak узнаёт у GitHub только номер последней версии. Ничего не ставится без твоего нажатия, а настройки сохраняются.
PadCloak GitHub'a yalnızca en son sürüm numarasını sorar. Sen tıklamadan hiçbir şey kurulmaz ve ayarların korunur.
Check now
Comprobar ahora
Jetzt prüfen
Verificar agora
Controlla ora
Sprawdź teraz
Проверить сейчас
Şimdi kontrol et
Help
Ayuda
Hilfe
Ajuda
Aiuto
Pomoc
Помощь
Yardım
Show the guide again
Ver la guía otra vez
Anleitung noch einmal zeigen
Ver o guia de novo
Rivedi la guida
Pokaż przewodnik ponownie
Показать руководство снова
Kılavuzu yeniden göster
Reporting opens a pre-filled message on GitHub, without your names or games. Nothing is sent until you confirm.
El informe abre un mensaje ya rellenado en GitHub, sin tus nombres ni tus juegos. No se envía nada hasta que lo confirmes.
Beim Melden öffnet sich eine vorausgefüllte Nachricht auf GitHub, ohne deine Namen oder Spiele. Gesendet wird erst, wenn du bestätigst.
O relato abre uma mensagem já preenchida no GitHub, sem seus nomes nem jogos. Nada é enviado até você confirmar.
La segnalazione apre un messaggio già compilato su GitHub, senza i tuoi nomi né i tuoi giochi. Non viene inviato nulla finché non confermi.
Zgłoszenie otwiera gotową wiadomość na GitHub, bez Twoich nazw i gier. Nic nie zostanie wysłane, dopóki nie potwierdzisz.
Откроется готовое сообщение на GitHub, без твоих названий и игр. Ничего не отправится, пока ты не подтвердишь.
Bildirim, GitHub'da adların ve oyunların olmadan hazır doldurulmuş bir mesaj açar. Sen onaylamadan hiçbir şey gönderilmez.
Start without waiting
Abrir sin esperar
Ohne Warten starten
Abrir sem esperar
Avvia senza aspettare
Uruchom bez czekania
Запустить не дожидаясь
Beklemeden başlat
A three-step guide to get started. It is also in Settings.
Una guía de tres pasos para empezar. También está en Ajustes.
Eine Anleitung in drei Schritten für den Einstieg. Sie ist auch in den Einstellungen.
Um guia de três passos para começar. Também está em Configurações.
Una guida in tre passaggi per iniziare. È anche nelle Impostazioni.
Przewodnik w trzech krokach na start. Jest też w Ustawieniach.
Руководство из трёх шагов для начала. Оно есть и в настройках.
Başlamak için üç adımlık bir kılavuz. Ayarlar'da da var.
The controller test and drift measurement also work with PlayStation controllers, with no other software, and with the Switch Pro over Bluetooth.
La prueba y la medición del drift también funcionan con mandos PlayStation, sin otro programa, y con el Switch Pro por Bluetooth.
Controller-Test und Drift-Messung klappen auch mit PlayStation-Controllern, ohne andere Software, und mit dem Switch Pro über Bluetooth.
O teste e a medição do drift também funcionam com controles PlayStation, sem outro programa, e com o Switch Pro por Bluetooth.
Il test e la misura del drift funzionano anche con i controller PlayStation, senza altri programmi, e con lo Switch Pro via Bluetooth.
Test i pomiar driftu działają też z kontrolerami PlayStation, bez innych programów, oraz ze Switch Pro przez Bluetooth.
Проверка и измерение дрифта работают и с геймпадами PlayStation, без других программ, и со Switch Pro по Bluetooth.
Test ve drift ölçümü, başka yazılım olmadan PlayStation kollarıyla ve Bluetooth üzerinden Switch Pro ile de çalışır.
Controller showing up twice? PadCloak spots DS4Windows, reWASD and others, and offers the right setup in one click.
¿El mando aparece dos veces? PadCloak detecta DS4Windows, reWASD y otros, y propone el ajuste correcto con un clic.
Controller doppelt? PadCloak erkennt DS4Windows, reWASD und andere und bietet die richtige Einstellung mit einem Klick an.
Controle em dobro? O PadCloak detecta DS4Windows, reWASD e outros, e oferece o ajuste certo com um clique.
Controller doppio? PadCloak riconosce DS4Windows, reWASD e altri, e propone l'impostazione giusta con un clic.
Kontroler widoczny dwa razy? PadCloak rozpoznaje DS4Windows, reWASD i inne, i jednym kliknięciem proponuje właściwe ustawienie.
Геймпад отображается дважды? PadCloak замечает DS4Windows, reWASD и другие и предлагает нужную настройку в один клик.
Kolun iki kez mi görünüyor? PadCloak DS4Windows, reWASD ve diğerlerini tanır, tek tıkla doğru ayarı önerir.
Drift history shows whether a stick is wearing out over time.
El historial del drift muestra si un joystick se desgasta con el tiempo.
Der Drift-Verlauf zeigt, ob sich ein Stick mit der Zeit abnutzt.
O histórico do drift mostra se um analógico se desgasta com o tempo.
La cronologia del drift mostra se uno stick si consuma nel tempo.
Historia driftu pokazuje, czy gałka zużywa się z czasem.
История дрифта показывает, изнашивается ли стик со временем.
Drift geçmişi, bir analoğun zamanla aşınıp aşınmadığını gösterir.
PadCloak also speaks Spanish, German and Portuguese.
PadCloak también habla español, alemán y portugués.
PadCloak spricht jetzt auch Spanisch, Deutsch und Portugiesisch.
O PadCloak também fala espanhol, alemão e português.
PadCloak parla anche spagnolo, tedesco e portoghese.
PadCloak mówi też po hiszpańsku, niemiecku i portugalsku.
PadCloak говорит и на испанском, немецком и португальском.
PadCloak artık İspanyolca, Almanca ve Portekizce de konuşuyor.
“Report a problem” prepares the message for GitHub, with nothing personal in it.
«Informar de un problema» prepara el mensaje para GitHub, sin nada personal.
„Problem melden“ bereitet die Nachricht für GitHub vor, ohne persönliche Daten.
“Relatar um problema” prepara a mensagem para o GitHub, sem nada pessoal.
«Segnala un problema» prepara il messaggio per GitHub, senza nulla di personale.
„Zgłoś problem” przygotowuje wiadomość dla GitHub, bez danych osobowych.
«Сообщить о проблеме» готовит сообщение для GitHub, без личных данных.
“Sorun bildir”, GitHub için kişisel bilgi içermeyen bir mesaj hazırlar.
Everything works: every button, trigger and stick responds.
Todo funciona: cada botón, gatillo y joystick responde.
Alles funktioniert: Jede Taste, jeder Trigger und jeder Stick reagiert.
Tudo funciona: cada botão, gatilho e analógico responde.
Funziona tutto: ogni tasto, grilletto e stick risponde.
Wszystko działa: każdy przycisk, spust i gałka reaguje.
Всё работает: каждая кнопка, курок и стик отвечают.
Her şey çalışıyor: her düğme, tetik ve analog yanıt veriyor.
No response: {0}\nIf you did press them, there is a problem.
Sin respuesta: {0}\nSi los pulsaste bien, hay un problema.
Keine Reaktion: {0}\nWenn du sie wirklich gedrückt hast, gibt es ein Problem.
Sem resposta: {0}\nSe você apertou mesmo, há um problema.
Nessuna risposta: {0}\nSe li hai premuti davvero, c'è un problema.
Brak reakcji: {0}\nJeśli na pewno były wciśnięte, jest problem.
Нет ответа: {0}\nЕсли всё точно было нажато, есть неисправность.
Yanıt yok: {0}\nBunlara gerçekten bastıysan bir sorun var.
Press every button, pull the triggers all the way and rotate the sticks.\nLeft to test: {0}
Pulsa todos los botones, aprieta los gatillos a fondo y haz girar los joysticks.\nFalta: {0}
Drücke alle Tasten, ziehe die Trigger ganz durch und drehe die Sticks im Kreis.\nNoch offen: {0}
Aperte todos os botões, puxe os gatilhos até o fim e gire os analógicos.\nFalta: {0}
Premi tutti i tasti, tira i grilletti fino in fondo e fai ruotare gli stick.\nManca: {0}
Naciśnij wszystkie przyciski, wciśnij spusty do końca i obróć gałkami.\nZostało: {0}
Нажми все кнопки, выжми курки до конца и поверни стики по кругу.\nОсталось: {0}
Tüm düğmelere bas, tetikleri sonuna kadar çek ve analogları çevir.\nKalan: {0}
Keep only {0}
Dejar solo {0}
Nur {0} behalten
Manter só {0}
Tieni solo {0}
Zostaw tylko {0}
Оставить только {0}
Yalnızca bunu bırak: {0}
Low battery: {0}. Time to recharge it.
Batería baja: {0}. Es hora de recargarlo.
Akku schwach: {0}. Zeit zum Aufladen.
Bateria fraca: {0}. Hora de recarregar.
Batteria bassa: {0}. È ora di ricaricarlo.
Niski poziom baterii: {0}. Czas naładować.
Низкий заряд: {0}. Пора зарядить.
Pil düşük: {0}. Şarj etme zamanı.
Visible
Visible
Sichtbar
Visível
Visibile
Widoczny
Виден
Görünür
Version {0}
Versión {0}
Version {0}
Versão {0}
Versione {0}
Wersja {0}
Версия {0}
Sürüm {0}
Test the buttons
Probar los botones
Tasten testen
Testar os botões
Prova i tasti
Sprawdź przyciski
Проверить кнопки
Düğmeleri test et
Keep only this one
Dejar solo este
Nur diesen behalten
Manter só este
Tieni solo questo
Zostaw tylko ten
Оставить только этот
Yalnızca bunu bırak
Hides every other connected controller
Oculta todos los demás mandos conectados
Versteckt alle anderen angeschlossenen Controller
Oculta todos os outros controles conectados
Nasconde tutti gli altri controller collegati
Ukrywa wszystkie pozostałe podłączone kontrolery
Скрывает все остальные подключённые геймпады
Bağlı diğer tüm kolları gizler
Tell me when a controller battery is low
Avisarme cuando la batería de un mando esté baja
Bescheid geben, wenn ein Controller-Akku schwach ist
Avisar quando a bateria de um controle estiver fraca
Avvisami quando la batteria di un controller è bassa
Powiadom mnie, gdy bateria kontrolera jest słaba
Сообщать, когда заряд геймпада низкий
Bir kolun pili azalınca haber ver
Button test: PadCloak checks that every button, trigger and stick responds, and tells you what is missing.
Prueba de botones: PadCloak comprueba que cada botón, gatillo y joystick responde, y te dice qué falta.
Tastentest: PadCloak prüft, ob jede Taste, jeder Trigger und jeder Stick reagiert, und sagt dir, was fehlt.
Teste dos botões: o PadCloak verifica se cada botão, gatilho e analógico responde e diz o que falta.
Test dei tasti: PadCloak controlla che ogni tasto, grilletto e stick risponda, e ti dice cosa manca.
Test przycisków: PadCloak sprawdza, czy każdy przycisk, spust i gałka reaguje, i mówi, czego brakuje.
Проверка кнопок: PadCloak проверяет, отвечают ли все кнопки, курки и стики, и показывает, чего не хватает.
Düğme testi: PadCloak her düğmenin, tetiğin ve analoğun yanıt verdiğini kontrol eder ve eksik olanı söyler.
“Keep only this one” hides every other controller in one click.
«Dejar solo este» oculta todos los demás mandos con un clic.
„Nur diesen behalten“ versteckt alle anderen Controller mit einem Klick.
“Manter só este” oculta todos os outros controles com um clique.
«Tieni solo questo» nasconde tutti gli altri controller con un clic.
„Zostaw tylko ten” ukrywa wszystkie pozostałe kontrolery jednym kliknięciem.
«Оставить только этот» скрывает все остальные геймпады в один клик.
“Yalnızca bunu bırak”, diğer tüm kolları tek tıkla gizler.
PadCloak tells you when a controller battery is low. You can turn this off in Settings.
PadCloak te avisa cuando la batería de un mando está baja. Se puede desactivar en Ajustes.
PadCloak sagt dir, wenn ein Controller-Akku schwach ist. Das lässt sich in den Einstellungen ausschalten.
O PadCloak avisa quando a bateria de um controle está fraca. Dá para desligar em Configurações.
PadCloak ti avvisa quando la batteria di un controller è bassa. Si può disattivare nelle Impostazioni.
PadCloak powiadamia, gdy bateria kontrolera jest słaba. Możesz to wyłączyć w Ustawieniach.
PadCloak сообщает, когда заряд геймпада низкий. Это можно отключить в настройках.
PadCloak, bir kolun pili azalınca haber verir. Bunu Ayarlar'dan kapatabilirsin.
Four new languages: Italian, Polish, Russian and Turkish.
Cuatro idiomas nuevos: italiano, polaco, ruso y turco.
Vier neue Sprachen: Italienisch, Polnisch, Russisch und Türkisch.
Quatro novos idiomas: italiano, polonês, russo e turco.
Quattro nuove lingue: italiano, polacco, russo e turco.
Cztery nowe języki: włoski, polski, rosyjski i turecki.
Четыре новых языка: итальянский, польский, русский и турецкий.
Dört yeni dil: İtalyanca, Lehçe, Rusça ve Türkçe.";
}
