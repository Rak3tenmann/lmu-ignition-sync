<p align="center"><img src="../assets/hai-o-pai-racing.png" width="260" alt="Hai-o-Pai Racing"></p>

# LMU Ignition Sync — Anleitung

**Hai-o-Pai Racing · Öffentliche Vorabversion 0.1.0**

Das Plugin gleicht einen rastenden Zündungsschalter mit der Zündung in Le Mans Ultimate ab. Nach dem Wechsel in den Fahrbetrieb wartet es eine Sekunde. Steht der Schalter auf Ein und die Spielzündung ist aus, sendet es die hinterlegte Zündungstaste. Stimmen beide Zustände überein, passiert nichts. Auch das Ausschalten funktioniert über denselben Abgleich.

## Einrichten

1. SimHub vollständig schließen und eine vorhandene `SimRig.LmuIgnition.dll` sichern.
2. Die DLL aus dem Testpaket in den SimHub-Programmordner kopieren, neben `SimHubWPF.exe`. Keine zweite Kopie des alten Plugins laden.
3. SimHub starten, das Plugin gegebenenfalls in der Pluginliste aktivieren und links **LMU Ignition Sync** öffnen.
4. Die Buttonbox bzw. den Controller auswählen.
5. **Learn switch** drücken: Schalter kurz auf Aus stehen lassen, anschließend innerhalb von 15 Sekunden auf Ein stellen. Alternativ die Tastennummer manuell eintragen. Die Nummerierung beginnt bei 1.
6. Bei **LMU ignition key** die in LMU zugewiesene Zündungstaste wählen, beispielsweise **I**. Buchstaben, Ziffern und F1–F12 ohne Zusatztasten werden unterstützt.
7. **Save settings** drücken. Damit startet die Synchronisierung automatisch. Die Liveanzeige in beiden Schalterstellungen kontrollieren. Falls Ein/Aus vertauscht sind, **Invert switch** aktivieren und erneut speichern.
8. LMU starten, Schalter auf Ein lassen und ins Auto einsteigen. Nach einer Sekunde sollte die Zündung eingeschaltet werden. Das LMU-Fenster muss aktiv sein, auch bei VR.

Beim Anlernen pausiert die Synchronisierung bis zum Speichern. Ein zusätzlicher Aktivierungshaken ist nicht nötig. Ganz abschalten lässt sich das Plugin in SimHubs Pluginliste.

## Noch zu testen

Die einstellbare Version wurde auf unserem LMU-Rig mit einer Racebox GTR erfolgreich getestet. Für andere Controller und Sonderfälle freuen wir uns über Rückmeldungen. Bitte insbesondere Wiedereinstieg, ausgeschalteten Schalter, Kaltstart mit bereits eingeschaltetem Schalter und USB-Wiederverbindung prüfen. Die vollständige Liste steht in [TESTING.md](TESTING.md).

Manche Geräte melden eine schon gehaltene Taste beim Start nicht sofort. Dann kann zunächst auch die Liveanzeige falsch sein. Eine nicht gelieferte Schalterstellung kann das Plugin nicht sicher erraten. In diesem Fall einmal Aus/Ein schalten und den Ablauf im Fehlerbericht nennen.

## Zurück zur alten Version

SimHub schließen, die DLL entfernen oder durch die gesicherte Version ersetzen, SimHub neu starten. Die Einstellungen liegen unter `%LOCALAPPDATA%\HaiOPaiRacing\LmuIgnitionSync\settings.xml`. Das Plugin installiert keinen Dienst und verändert keine LMU-Konfigurationsdateien.
