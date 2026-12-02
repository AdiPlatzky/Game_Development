<div dir="rtl" lang="he">

# מטלה 5 | OralQuest: הגינה שלי

**מגישה:** עדי פלצקי

| מה | קישור |
|---|---|
| מסמך הרכיבים הדרמטיים | [dramatic-elements.md](dramatic-elements.md) |
| **העלילה ב־Twine, לשחק בדפדפן (GitHub Pages)** | [https://adiplatzky.github.io/Game_Development/Week-05/garden-story.html](https://adiplatzky.github.io/Game_Development/Week-05/garden-story.html) |
| קובץ העלילה בריפוזיטורי | [garden-story.html](garden-story.html) |
| קובץ לייבוא ב־Twine (למפת הסיפור) | [garden-twine-import.html](garden-twine-import.html) |
| פרויקט Unity | [OralQuest](OralQuest/) |
| המשחק הניתן לשחק (גרסה עדכנית, כולל הגינה והאירוע החי) | [itch.io](https://gameplay-withadi.itch.io/oralquest-6) |
| גרסת מטלה 4 (הישנה) | [itch.io](https://gameplay-withadi.itch.io/oralquest-week-4) |

## הפעלת האירוע החי

1. פותחים את `Week-05/OralQuest` ב־Unity 6000.6.7f1.
2. פותחים את הסצנה `Assets/Scenes/DustLevel.unity` ולוחצים Play.
3. בזמן האירוע (1 בדצמבר 2026 עד 1 במרץ 2027) מופיעים באנר "עונת הפריחה בגינה", רקע ירוק ואבק ורוד.
4. כדי לכבות מרחוק: ב־[live-config.json](OralQuest/Assets/LiveOps/live-config.json) משנים את `"enabled": true` ל־`false`, עושים Commit ל־main, ולוחצים Play מחדש (ייתכן עיכוב של כמה דקות).
5. לבדיקה אחרי תאריך האירוע: מעדכנים באותו קובץ את `endUtc`.

פרטי המימוש נמצאים בסעיף 10 של [המסמך](dramatic-elements.md).

## שימוש ב־AI

מסמך הרכיבים הדרמטיים, טיוטת הסיפור ב־Twine, הגרף וקוד האירוע החי נכתבו בעזרת Claude Code, על בסיס מסמכי התכנון הקודמים והחלטות המגישה (קהל היעד, נושא הגינה ודף התרגילים). קוד האירוע החי נבדק בהרצה אוטומטית: טעינת העותק המקומי, מעבר אליו כשהקובץ ברשת לא זמין, צביעת האבק והרקע, ודחיית קובץ לא תקין.

</div>
