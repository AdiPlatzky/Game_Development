<div dir="rtl" lang="he">

# OralQuest – סודות מתחת לאבק | מטלה 4

משחק לתרגול תנועות הפה והשפתיים. השחקן מעיף אבק בעזרת תנועות הפה, חושף קוד סודי ובוחר את המגירה המתאימה כדי לגלות את האוצר.

## איך משחקים?

[קישור למשחק ב־itch.io](https://gameplay-withadi.itch.io/oralquest-week-4)

1. פותחים את המשחק בדפדפן ומאשרים גישה למצלמה.
2. פותחים את הפה ואז מכווצים את השפתיים לצורת נשיקה. כל תנועה מזוהה חושפת רמז.
3. לאחר חשיפת חמש הספרות, בוחרים את הקוד הנכון ומגיעים למסך הניצחון. אם טועים, אפשר לבחור שוב.

להרצה ב־Unity: פותחים את הפרויקט בגרסה 6000.6.7f1, נכנסים לסצנה `DustLevel` ולוחצים Play. זיהוי הפנים מתבצע באמצעות Sentis.

## פיזיקה

| דרישה | איך מימשתי |
| --- | --- |
| CharacterController | `WindCaster` מזיז את מקור הרוח מול האבק הבא בעזרת `Move`. |
| Rigidbody | לרוח יש גוף פיזיקלי דינמי ללא כוח כבידה. |
| AddForce | `WindMover` משגר את הרוח באמצעות `VelocityChange`. |
| Raycast | לפני השיגור נבדק אם גוש האבק נמצא במסלול הרוח. |
| Collision | `OnCollisionEnter` מזהה את הפגיעה, קורא את מהירותה היחסית ואת נקודת המגע, ומסיר את האבק. |

אם הרוח לא פוגעת באבק, הרמז עדיין נחשף כדי לא לדרוש מהשחקן תרגיל נוסף בגלל תקלה. אפשר לבדוק פגיעה בפועל בהודעות `Raycast hit` ו־`Collision` ב־Console.

## ארכיטקטורה

חילקתי את הסקריפטים לתיקיות לפי אחריות: Input, Gameplay, Physics, UI, Presentation ו־GameFlow. ניסויים קודמים נמצאים ב־Legacy.

</div>

```mermaid
classDiagram
    FaceLandmarkDetector --> DeviceCameraController : reads frames
    OralMovementDetector --> FaceLandmarkDetector : reads scores
    OralMovementDetector ..> DustSpawner : MovementCompleted
    DustSpawner --> WindCaster : AlignAndGetLaunchPosition
    WindCaster --> CharacterController : Move
    DustSpawner --> WindMover : Instantiate and Initialize
    WindMover --> Rigidbody : AddForce
    WindMover ..> DustSpawner : completion callback
    DustSpawner ..> CluePresenter : ClueRevealed
    DustSpawner ..> PuzzleManager : Completed
    PuzzleManager ..> PuzzleView : PuzzleAvailable and WrongAnswer
    PuzzleView --> PuzzleManager : ChooseDrawer
    PuzzleManager --> GameManager : CompleteLevel
    VictoryScreen --> GameManager : reads results
    ResponsiveGameCamera --> Camera : orthographicSize
```

<div dir="rtl" lang="he">

החצים הרציפים מציגים תלויות וקריאות לפונקציות. החצים המקווקווים מציגים הודעות מהשולח למקבל (אירועים או callback).

| אירוע | שולח | מקבל |
| --- | --- | --- |
| MovementCompleted | OralMovementDetector | DustSpawner |
| ClueRevealed | DustSpawner | CluePresenter |
| Completed | DustSpawner | PuzzleManager |
| PuzzleAvailable, WrongAnswer | PuzzleManager | PuzzleView |

ההרשמה לאירועים מתבצעת ב־`OnEnable` וביטול ההרשמה ב־`OnDisable`.

## החלטות ארכיטקטוניות

- בחרתי באירועים במקום קריאה ישירה ממערכת זיהוי הפנים למשחק, כדי שאוכל לשנות את תגובת המשחק בלי לשנות את מערכת הזיהוי.
- הפרדתי את חוקי החידה והתצוגה למחלקות שונות במקום להשאיר הכול במחלקה אחת. כך שינוי בכפתורים לא מחייב שינוי בחוקי החידה.
- שמרתי ערכי כוונון כמו מהירות הרוח וספי הזיהוי ב־Inspector באמצעות `SerializeField`, במקום ScriptableObject, כי כרגע יש רק שלב אחד.

## Singleton

השתמשתי ב־`GameManager.Instance` וב־`DontDestroyOnLoad` כדי להעביר את תוצאות התרגול למסך הניצחון בלי ליצור מנהל חדש בכל סצנה. הנתונים נשמרים בזמן הריצה בלבד. במערכת זיהוי הפנים יש גם אינדקסים סטטיים קבועים שמתארים את מבנה המודל.

## איך מוסיפים חפץ חדש?

כדי לשנות את סוג האבק, יוצרים Prefab עם Collider מתאים ומחליפים את השדה `Dust Prefab` ב־Inspector. אם חוקי ההסרה נשארים זהים, לא צריך לשנות קוד.

## בדיקות ותיעוד

בדקתי את המשחק לאחר השינויים בעורך Unity. במטלה 3 זיהוי הפנים עבד בדפדפן במחשב ובאייפון במצב אנכי. יש לבדוק את גרסת ה־Web החדשה לאחר ההעלאה.

המשחק הוא אב־טיפוס לימודי ולא כלי רפואי מאומת.

- [תרשים התכנון המקורי](ArchitecturePlan.md)
- [יומן שימוש ב־AI וביקורת קוד](AI_USAGE.md)

**מפתחת:** עדי פלצקי

</div>
