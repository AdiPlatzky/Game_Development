# הברקה 💡

משחק חידה בתלת־ממד: מסתובבים בכיכר שוק, אוספים רמזים ומפענחים פתגם נסתר.

- **משחק ב-itch.io:** https://gameplay-withadi.itch.io/havraka
- **יומן שימוש ב-AI:** [AI_LOG.md](AI_LOG.md)

## הסיפור

בוקר בשוק הכפר, והתכשיט היקר ביותר נעלם מהדוכן. שלושה אנשים עמדו בסביבה. השחקן חוקר, אוסף רמזים, מצלצל בפעמון האזעקה ורואה מי נבהל, ואז מקליד את הפתגם שמסתתר בסצנה.

## איך משחקים

| פעולה | מקש |
|---|---|
| התחלה | כפתור "התחילו לחקור" |
| הליכה ומבט | WASD + עכבר |
| בדיקת רמז (כשמופיעה ההנחיה) | E |
| צלצול בפעמון (שיגור הכדור) | F |
| יומן הרמזים והקלדת הפתרון | Tab |
| שחרור העכבר | Esc |

- **ניצחון:** הקלדת הפתגם הנכון.
- **הפסד:** נגמרו הניסיונות (ברירת מחדל: 5, ניתן לשינוי ב-Inspector). תשובה ריקה לא נספרת.

## איך מריצים

1. פותחים את הפרויקט ב-Unity 6000.6.7f1.
2. פותחים את `Assets/HavrakahA4/Scenes/H01_MarketTheft.unity` ולוחצים Play.

הסצנה נוצרת בעזרת `MarketSceneBuilder` (תפריט **Havrakah A4 > Build market theft scene**) על בסיס סצנת הדוגמה של חבילת MedievalEnvironmentPack. בנייה מחדש דורסת שינויים ידניים בסצנה.

## שימוש בפיזיקה

| תכונה | איפה |
|---|---|
| CharacterController | `A4Explorer` |
| Rigidbody | הכדור שמול הפעמון |
| AddForce | `A4BellLauncher` |
| SphereCast | `A4ClueInteractor` |
| Collision ותכונותיו (`relativeVelocity`, `contactCount`) | `A4BellCollision` |

## מבנה המחלקות

```mermaid
classDiagram
    class A4PuzzleState {
        +ClueFound event
        +PuzzleSolved event
        +PuzzleFailed event
        +RegisterClue()
        +Submit()
    }
    class A4BellCollision {
        +BellRang event
    }
    class A4ClueInteractor {
        +FocusChanged event
    }

    A4ClueInteractor ..> A4Clue : Inspect
    A4Clue --> A4PuzzleState : RegisterClue
    A4BellLauncher --> Rigidbody : AddForce
    A4BellCollision --> Rigidbody : detects collision
    A4BellCollision --> A4PuzzleState : RegisterClue
    A4SuspectReaction --> A4BellCollision : subscribes BellRang
    A4BellSound --> A4BellCollision : subscribes BellRang
    A4ScreenFlow --> A4PuzzleState : reads IsOver
    A4AnswerView --> A4PuzzleState : Submit
    A4JournalView --> A4PuzzleState : subscribes ClueFound
    A4EndView --> A4PuzzleState : subscribes PuzzleSolved, PuzzleFailed
    A4PromptView --> A4ClueInteractor : subscribes FocusChanged
```

| רכיב | אחריות |
|---|---|
| `A4Explorer` | תנועה ומבט של השחקן |
| `A4ClueInteractor` | איתור הרמז שמולו עומד השחקן |
| `A4Clue` | רמז בסצנה |
| `A4PuzzleState` | חוקי החידה |
| `A4BellLauncher` | שיגור הכדור |
| `A4BellCollision` | זיהוי פגיעה בפעמון |
| `A4BellSound` | צליל הפעמון |
| `A4SuspectReaction` | תגובת החשוד לפעמון |
| `A4ScreenFlow` | בחירת המסך המוצג ומצב העכבר |
| `A4AnswerView` | הקלדת תשובה |
| `A4JournalView` | הצגת הרמזים שנאספו |
| `A4PromptView` | הנחיית "לחצו E" |
| `A4EndView` | הודעת ניצחון או הפסד |
| `A4Rtl` | סידור טקסט עברי לתצוגה |

קוד המשחק לא מכיר את הממשק. כל הרשמה לאירוע ב-`OnEnable` מבוטלת ב-`OnDisable`.

## החלטות ארכיטקטורה

1. **אירועים במקום הפניה ישירה.** הפעמון לא יודע על החשוד, על הצליל או על הממשק. כל אחד מהם נרשם ל-`BellRang`. החלופה: ש-`A4BellCollision` יקרא לכל אחד, ואז כל תגובה חדשה הייתה משנה אותו.
2. **SphereCast במקום Raycast לבדיקת רמזים.** קרן דקה דורשת כיוון מדויק. כך הקושי נשאר בחשיבה ולא בכיוון העכבר.
3. **ממשק מחולק לרכיבים קטנים** במקום מחלקת HUD אחת, כדי שאפשר יהיה לשנות מסך אחד בלי לגעת באחרים.

## איך מוסיפים רמז או חשוד

- **רמז:** אובייקט עם Collider ועם `A4Clue`, וממלאים `Puzzle`, `Clue Id` ייחודי, `Title` ו-`Description`. לא משנים קוד.
- **תגובה חדשה לפעמון:** מוסיפים `A4SuspectReaction` לדמות, או כותבים רכיב חדש שנרשם ל-`BellRang`.

## סינגלטון ומשתנים סטטיים

אין סינגלטונים ואין מצב סטטי. `A4Rtl` הוא פונקציה סטטית ללא מצב.

## קרדיטים

- הגופן David Libre ברישיון SIL OFL ([רישיון](Assets/HavrakahA4/Fonts/OFL.txt)).
- המודלים מחבילת MedievalEnvironmentPack.

## מבנה ותלויות

הקוד של המשחק המוגש נמצא ב-`Assets/HavrakahA4`. הסצנה תלויה גם בחבילת `MedievalEnvironmentPack` ובקובצי ה-prefab שב-`Assets/Scenes`, ולכן אין למחוק או להזיז אותם מחוץ ל-Unity.

## גרסאות מוקדמות

`A4_Havrakah` ו-`A4_AtGrassLevel` הם אבות־טיפוס שאינם כלולים בבנייה.
