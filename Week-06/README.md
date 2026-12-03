<div dir="rtl" lang="he">

# מטלה 6 | OralQuest: הגינה שלי

**מגישה:** עדי פלצקי

המשחק מיועד למי שמתרגל בבית תרגילי פה ולסת של קלינאית תקשורת (למשל אחרי שבץ או עם פרקינסון), בערך שלוש פעמים ביום לפני האוכל. כל תנועה נכונה מנקה ערימת עלים בגינה ומצמיחה נבט. בסוף נטמן זרע וכל הגינה פורחת. אין שעון, אין ניקוד ואין כישלון.

| מה | קישור |
|---|---|
| המשחק ב־itch.io (חלק א) | [itch.io](https://gameplay-withadi.itch.io/oralquest-6) |
| מאגר העולם התלת־ממדי (חלק ב) | https://github.com/AdiPlatzky/OralQuest-Garden-3D |
| העולם התלת־ממדי ב־itch.io (חלק ב) | [itch.io](https://gameplay-withadi.itch.io/oralquest-garden-3d) |
| קוד המשחק (מאגר זה) | [OralQuest](OralQuest/) |
| קוד העולם התלת־ממדי (עותק בתוך מאגר זה) | [OralQuest-Garden-3D](OralQuest-Garden-3D/) |
| מסמך הרכיבים הדרמטיים (מטלה 5) | [dramatic-elements.md](../Week-05/dramatic-elements.md) |

**איך מריצים:** פותחים את `OralQuest` ב־Unity 6000.6.7f1 ולוחצים Play. הסצנה הראשונה היא `MainMenu`. אם אין מצלמה, לוחצים על הכפתור "עשיתי" (או על מקש רווח) והמשחק ממשיך כרגיל.

## חלק א1: 30 השניות הראשונות

השחקן פותח את המשחק ורואה תפריט עם ארבעה ביקורים. הביקור הראשון, "ביקור ראשון", הוא תהליך הפתיחה: שלוש חזרות בלבד, הדרכה מלאה, ובסיומו כל הגינה פורחת.

| שניות (הערכה) | מה קורה | מה השחקן לומד |
|---|---|---|
| 0 עד 5 | כרטיס פתיחה: פנים מונפשות שפותחות את הפה ומכווצות שפתיים, ומשפט אחד | מה עושים, בלי לקרוא הרבה |
| 5 עד 15 | ההוראה "פתחו את הפה לאט" ואז "עכשיו כווצו את השפתיים", נחמה אומרת "שלום, אני נחמה" | הצעד הבא תמיד כתוב על המסך |
| 15 עד 22 | הרוח מגיעה, ערימת עלים נעלמת ונבט יוצא, נשמע פעמון | **החוויה המרכזית:** התנועה שלי משנה את הגינה, מיד |
| 22 עד 35 | עוד שתי חזרות ואז בחירת זרע לפי הבקשה של נחמה | יש גם משהו לחשוב עליו, בלי לחץ |
| 35 עד 40 | הגינה פורחת, צליל צ'ימס וכרטיס סיום | תחושת השלמה, והזמנה לביקור נוסף |

**תקינות (30 שניות בלי תקלות).** בבדיקה אוטומטית (ללא מצלמה) הורצו ארבעת הביקורים מההתחלה ועד הסיום, כולל בחירה שגויה ובקשת רמז, ולא נרשמה אף שגיאה במשחק. אם יש מצלמה שתפוסה בידי תוכנה אחרת, Unity עצמו רושם הודעת שגיאה על המצלמה, והמשחק ממשיך לעבוד עם הכפתור "עשיתי". מצלמה חסרה או הרשאה שנדחתה נרשמות כאזהרה בלבד, והמשחק ממשיך עם הכפתור "עשיתי".

**הבנה (Build).** ההוראה נלמדת בעשייה: אנימציית הפנים בכרטיס הפתיחה, ובהמשך משפט הוראה אחד בכל רגע (`ExercisePrompt`). אין חלון הסבר ארוך.

**חוויה (Experience).** הרעיון המרכזי של המשחק הוא שתנועת פה בריאה "מטפחת" גינה. כבר בחזרה הראשונה השחקן רואה ערימת עלים נעלמת, נבט צומח ומשמיע צליל. החוויה הזאת היא אותה חוויה בכל הביקורים.

**צלילי חוץ והמשכיות.** לאורך כל המשחק (גם בתפריט) נשמעים רוח עדינה וציוץ ציפורים, כמו ביציאה לגינה. הפרחים שגדלו נשארים בערוגה גם בביקור הבא, ונחמה מציינת "זה הביקור מספר N". הנתונים נשמרים רק במכשיר, ואין בהם מידע על השחקן.

**עניין (Interest).** אחרי 30 השניות יש סיבה להמשיך: ביקור נוסף עם מפה שונה, זרעים בצבעים שונים, וחידה קטנה ("אולי משהו צהוב לפינה?"). המשחק שונה ממשחקים אחרים כי השליטה היא בפנים של השחקן, והקצב קבוע על ידי השחקן ולא על ידי המשחק.

### הנדסת תוכנה: רכיבים קטנים וממוקדים

כל רכיב אחראי להתנהגות אחת. כל המאפיינים נקבעים בעורך של Unity (שדות `SerializeField` עם הסברים), והמספרים שנשארו בקוד הם קבועים עם שם שמסביר מדוע (למשל מידות המודל של זיהוי הפנים, שנקבעות בידי הקבצים של המודל).

| רכיב | אחריות יחידה | קוד |
|---|---|---|
| `RepetitionSequence` | מכונת מצבים: פה פתוח ואז שפתיים מכווצות הן חזרה אחת | [RepetitionSequence.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/RepetitionSequence.cs#L25) |
| `OralMovementDetector` | הופך מדידות פנים לאירוע "חזרה הושלמה" | [OralMovementDetector.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Input/OralMovementDetector.cs#L9) |
| `FaceLandmarkDetector` | זיהוי פנים ומדדי תנועה מהמצלמה | [FaceLandmarkDetector.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Input/FaceLandmarkDetector.cs#L9) |
| `DustSpawner` | מציב ערימות עלים לפי המפה ומנקה אותן אחת אחת | [DustSpawner.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Gameplay/DustSpawner.cs#L10) |
| `WindMover` | הרוח: קרן בדיקה, כוח ותגובה להתנגשות (פיזיקה ממטלה 4) | [WindMover.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Physics/WindMover.cs#L5) |
| `SeedPuzzle` | בחירת הזרע, רמזים וספירת טעויות | [SeedPuzzle.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Gameplay/SeedPuzzle.cs#L9) |
| `SeedChoiceBuilder` | בוחר זרעים ומערבב את מקום התשובה הנכונה | [SeedChoice.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/SeedChoice.cs#L38) |
| `LayoutRules` | בודק שמפה חוקית: הרוח מגיעה לכל ערימה | [LayoutRules.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/LayoutRules.cs#L9) |
| `LevelLoader` | טוען את הרמה שנבחרה ומחיל אותה על הסצנה | [LevelLoader.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/GameFlow/LevelLoader.cs#L9) |
| `DifficultyAdvisor` | כלל ההתאמה הדינמית ממסמך מטלה 5 | [DifficultyAdvisor.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/DifficultyAdvisor.cs#L19) |
| `GardenBloom` | נבטים צומחים ופרחים נפתחים | [GardenBloom.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Presentation/GardenBloom.cs#L9) |
| `ChimePlayer` | צלילי פעמון שנוצרים בקוד | [ChimePlayer.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Presentation/ChimePlayer.cs#L8) |
| `AmbientSound` | צלילי חוץ לאורך כל הזמן: רוח וציפורים | [AmbientSound.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Presentation/AmbientSound.cs#L9) |
| `AmbientSynth` | יוצר את הרוח והציוץ מחישוב (בלי קבצי שמע) | [AmbientSynth.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/AmbientSynth.cs#L7) |
| `GardenMemory` | מה שהגינה זוכרת בין ביקורים: מספר ביקורים והפרחים שנשארו | [GardenMemory.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/GardenMemory.cs#L23) |
| `GardenKeeper` | מציג את הפרחים מביקורים קודמים ושומר את אלה של היום | [GardenKeeper.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Presentation/GardenKeeper.cs#L7) |
| `NarratorView` | הדברים שנחמה אומרת, ניתנים לעריכה | [NarratorView.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/UI/NarratorView.cs#L7) |
| `ExercisePrompt` | ההוראה היחידה שהשחקן צריך עכשיו | [ExercisePrompt.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/UI/ExercisePrompt.cs#L4) |
| `ManualRepetitionButton` | הכפתור "עשיתי" ומקש רווח (גם בלי מצלמה) | [ManualRepetitionButton.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/UI/ManualRepetitionButton.cs#L9) |
| `ResponsiveHud` | מעבר בין פריסת טלפון לפריסת מחשב | [ResponsiveHud.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/UI/ResponsiveHud.cs#L10) |
| `LiveConfigLoader` | הגדרות חיות ואירוע עונתי (מטלה 5) | [LiveConfigLoader.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/LiveOps/LiveConfigLoader.cs#L7) |

### תיעוד

לכל רכיב יש הערת `summary` שמסבירה מה הוא עושה, ושדות העורך כוללים הסבר (`Tooltip`). המסמך הזה מקשר לשורות הרלוונטיות. את סצנת הגינה בונה כלי עורך שאפשר להריץ שוב: [GardenSceneBuilder.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Editor/GardenSceneBuilder.cs#L28) (תפריט `OralQuest / Build Garden`).

### בדיקות יחידה

הבדיקות נמצאות ב־`Assets/Tests/EditMode` ורצות ב־Unity דרך `Window > General > Test Runner` או משורת הפקודה:

```
Unity.exe -batchmode -projectPath OralQuest -runTests -testPlatform EditMode -assemblyNames OralQuest.Tests -testResults results.xml
```

| קובץ בדיקות | מה נבדק |
|---|---|
| [RepetitionSequenceTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/RepetitionSequenceTests.cs#L3) | פתיחה ואז כיווץ, כיווץ בלי פתיחה, איבוד פנים, ערכי סף מדויקים |
| [SeedChoiceBuilderTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/SeedChoiceBuilderTests.cs#L5) | מספר זרעים, ללא כפילויות, אקראיות מבוקרת, מקום התשובה משתנה |
| [LevelTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/LevelTests.cs#L5) | ארבע רמות, מספר חזרות זהה ברמות הקושי, כל מפה חוקית (הרוח מגיעה, בתוך המסך, בלי חפיפה) |
| [AdvisorAndTextTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/AdvisorAndTextTests.cs#L5) | כלל ההתאמה הדינמית, קובץ ההגדרות החיות, סידור טקסט בעברית |
| [AdvisorAndTextTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/AdvisorAndTextTests.cs#L148) | הפונקציה שמזיזה נבטים בצמיחה |
| [GardenMemoryAndSoundTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/GardenMemoryAndSoundTests.cs#L5) | זיכרון הגינה: סדר המקומות, החלפת הישן כשהגינה מלאה, שמירה וטעינה, קובץ פגום |
| [GardenMemoryAndSoundTests.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Tests/EditMode/GardenMemoryAndSoundTests.cs#L89) | צלילי הרוח והציוץ: אורך, טווח, קביעות לפי seed, התחלה וסיום שקטים |

תוצאה אחרונה: 70 בדיקות, כולן עברו.

**מה עוד מתוכנן (לא ממומש בהגשה זו).** הליכה חופשית בגינה, גריפת עלים, השקיה וחנות שתילים עם מגוון של צמחים ועצים. הרעיון נולד אחרי שניסיתי את המשחק, והוא יהיה השלב הבא. כרגע הגינה מוצגת כערוגה אחת שמתמלאת לאורך הביקורים.

## חלק א2: שלוש רמות ומפות

בתפריט הפתיחה יש ארבע כניסות. אחרי "ביקור ראשון" (הדרכה) שלוש רמות קושי שנבחרות ידנית. **מספר החזרות זהה בשלוש הרמות (5)**, כי הוא נקבע בידי הקלינאית. הרמה משנה את המפה ואת המשחק סביב התרגיל, כפי שתוכנן במסמך מטלה 5.

| | נביט (קל) | ניצן (בינוני) | פריחה (קשה) |
|---|---|---|---|
| מפה | שורה ישרה של חמש ערימות | ערוגה מזגזגת: ערימות גבוהות ונמוכות לסירוגין | ערוגה פזורה בשתי שורות, הסדר קופץ משמאל לימין |
| זרעים לבחירה | 1, בלי חידה | 2 | 4 |
| רמז | מוצג מיד | אחרי בחירה שגויה | בלחיצה על "רמז" |
| קישוטים בגינה | 3 | 6 | 10 |

![תפריט הפתיחה](images/00_menu_landscape.png)

*תפריט הפתיחה*

![ביקור ראשון: כרטיס הפתיחה](images/L0_1_start_landscape.png)

*ביקור ראשון: כרטיס הפתיחה*

![נביט: שורה ישרה (בלי האירוע החי)](images/L1_1_start_no_event_landscape.png)

*נביט: שורה ישרה (בלי האירוע החי)*

![ניצן: ערוגה מזגזגת](images/L2_1_start.png)

*ניצן: ערוגה מזגזגת*

![פריחה: ערוגה פזורה](images/L3_1_start_landscape.png)

*פריחה: ערוגה פזורה*

![בחירת זרע ברמה הקשה](images/L3_3_seed_landscape.png)

*בחירת זרע ברמה הקשה*

![הגינה פורחת](images/L3_5_bloom_landscape.png)

*הגינה פורחת*

![כרטיס הסיום](images/L0_6_end_landscape.png)

*כרטיס הסיום*


**איך המפות משתמשות בכלים שנלמדו.** המפה היא רשימת מיקומים בנתוני הרמה ([LevelDefinition.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/LevelDefinition.cs#L34)), והעולם בנוי מאובייקטים תלת־ממדיים שנראים במצלמה אורתוגרפית (העולם בנוי מאובייקטים תלת־ממדיים בעומקים שונים (ערוגה, גדר, עצים ועננים)). הרוח היא גוף פיזיקלי (`Rigidbody`, `AddForce`, התנגשות), והיא יוצאת מלמטה ופוגעת בערימה. לכן יש כלל מפה, שנבדק בבדיקות: ערימה שמנקים מאוחר יותר לא יכולה להיות מתחת לערימה אחרת באותו טור, אחרת הרוח נעצרת בה ([LayoutRules.cs](https://github.com/AdiPlatzky/Game_Development/blob/main/Week-06/OralQuest/Assets/Scripts/Core/LayoutRules.cs#L15)). בנוסף נבדק שכל ערימה נמצאת בתוך שטח המסך ושאין חפיפה.

**הערה על הרמה הקשה.** הרמה הקשה קשה יותר בגלל בחירת הזרע ופיזור הערימות, ולא בגלל שינוי בתרגיל עצמו. אין מגבלת זמן ואין עונש.

## חלק ב: עולם בממד אחר

המשחק שלי נבנה מאובייקטים תלת־ממדיים אבל נראה ומשוחק כמשחק **דו־ממדי** (מצלמה אורתוגרפית ושליטה במישור אחד). לכן בחלק ב בניתי עולם **תלת־ממדי** עם `Terrain`, בפרויקט נפרד: גינה עם גבעות, שביל חצוב ועצים אקראיים. הפרויקט, ההסבר והמשחק ב־itch.io נמצאים במאגר נפרד: https://github.com/AdiPlatzky/OralQuest-Garden-3D

## שימוש ב־AI

המשחק, הבדיקות, מסמך זה והעולם התלת־ממדי נכתבו בעזרת Claude Code, על בסיס החלטות העיצוב שלי (הגינה, השמות, הרמות ודף התרגילים של הקלינאית). את המשחק בדקתי בעצמי עם המצלמה, ובנוסף הורצו בדיקות אוטומטיות וצילומי מסך כדי לוודא שהוא עובד מההתחלה ועד הסוף.

</div>
