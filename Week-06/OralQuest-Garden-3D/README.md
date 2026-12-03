<div dir="rtl" lang="he">

# OralQuest | גינה בתלת־ממד (מטלה 6, חלק ב)

**מגישה:** עדי פלצקי

עולם תלת־ממדי קטן שנבנה ב־Unity עם `Terrain`: גינה עם גבעות, טבעת הרים מסביב, שביל שנחצב באדמה, עצים, שיחים, פרחים וסלעים. **כל גינה נוצרת באקראי**, ובלחיצה על `R` נוצרת גינה חדשה.

**התרגיל הרפואי מזיז את המשחק.** כמו ב־OralQuest, התנועה היא תרגיל של קלינאית תקשורת: פותחים את הפה לאט ואחר כך מכווצים שפתיים. הגנן לא הולך בעצמו: **כל חזרה שהושלמה מקדמת אותו לנקודה הבאה בשביל**, עד ערוגת הפרחים.

| מה | קישור |
|---|---|
| המשחק ב־itch.io (לשחק בדפדפן) | https://gameplay-withadi.itch.io/oralquest-garden-3d |
| המשחק האמיתי (OralQuest, דו־ממדי) | [Game_Development / Week-05](https://github.com/AdiPlatzky/Game_Development/tree/main/Week-05) |

## למה תלת־ממד?

המשחק האמיתי, OralQuest, הוא משחק **דו־ממדי**: הכול קורה על מישור אחד, שנראה במצלמה שטוחה מלמעלה (האבק, הרוח והחזרות). לפי ההנחיות של מטלה 6, חלק ב', משחק דו־ממדי בונה רמה אחת בממד השני, ולכן כאן נבנה עולם **תלת־ממדי באמצעות `Terrain`**.

הפרויקט הזה **נפרד** מהמשחק האמיתי: מאגר נפרד ב־GitHub ומשחק נפרד ב־itch.io. את זיהוי הפנים ואת רצף התרגיל הוא לוקח מ־OralQuest (אותו קוד, עם אותם ערכי סף שנקבעים בידי הקלינאית).

## איך משחקים

1. מתיישבים מול המצלמה ומאשרים אותה בדפדפן (אפשר גם בלי).
2. כשכתוב "פתחו את הפה לאט", פותחים את הפה. כשכתוב "עכשיו כווצו את השפתיים", מכווצים שפתיים כמו בנשיקה.
3. בכל חזרה שהושלמה: הגנן הולך בשביל לנקודה הבאה, הציפור צופית באה אליו, נשמע צליל רך, והמונה עולה ("3 מתוך 8").
4. אחרי החזרה האחרונה מופיעה ההודעה "הגעתם לערוגה. הגינה פורחת".

אין זמן, ניקוד או כישלון. אם אין מצלמה, או שלא אישרתם אותה, המשחק לא נתקע ולא מציג שגיאה: לוחצים על הכפתור הגדול "עשיתי" או על מקש הרווח (`Space`), וזה נספר בדיוק כמו חזרה שזוהתה במצלמה.

| פעולה | איך |
|---|---|
| חזרה בתרגיל, במצלמה | פתיחת פה ואחר כך כיווץ שפתיים |
| חזרה בתרגיל, בלי מצלמה | הכפתור "עשיתי" או `Space` |
| סיבוב המצלמה סביב הגנן | `Q` / `E` |
| גינה אקראית חדשה | `R` או הכפתור "גינה חדשה" |

מספר החזרות עד הערוגה נקבע ב־Inspector (`repetitionsToReachBed` באובייקט `Garden Bootstrap`, ברירת מחדל 8). הליכה חופשית עם `WASD` קיימת רק לבדיקות, מאחורי מתג `allowFreeWalking` ב־`Gardener`, והוא **כבוי** כברירת מחדל.

## איך התרגיל מזיז את המשחק

| רכיב | תפקיד | איפה בקוד |
|---|---|---|
| זיהוי הפנים | מודל זיהוי פנים שרץ במחשב של השחקנית (Unity Inference Engine), ומחשב כמה הלסת פתוחה וכמה השפתיים מכווצות | [`FaceLandmarkDetector`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/FaceInput/FaceLandmarkDetector.cs#L9), [`DeviceCameraController`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/FaceInput/DeviceCameraController.cs#L12) |
| רצף התרגיל | מכונת מצבים טהורה בת שני שלבים (פה פתוח, ואז שפתיים מכווצות). חזרה נספרת רק בסיום הרצף | [`RepetitionSequence`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/RepetitionSequence.cs#L27) |
| מקור החזרות | מחבר את הרצף ואת הדיווח הידני לאירוע אחד, `MovementCompleted` | [`OralMovementDetector`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/FaceInput/OralMovementDetector.cs#L10) |
| התקדמות בשביל | כל חזרה מתקדמת ל"נקודת עצירה" הבאה: השביל מחולק לחלקים שווים, לפי מספר החזרות | [`ExerciseJourney`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/ExerciseJourney.cs#L11), [`OnRepetition`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/ExerciseJourney.cs#L86) |
| חלוקת השביל | השביל הוא קו על הקרקע, והמיקום הוא "מרחק שנעבר". מכאן מחושבות נקודות העצירה | [`RoutePath`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/RoutePath.cs#L12), [`WaypointDistance`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/RoutePath.cs#L48), [`JourneyProgress`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/JourneyProgress.cs#L10) |
| הליכה חלקה | הגנן הולך בהאצה ובהאטה רכות לנקודה הבאה. הגובה נלקח ישר מנתוני הקרקע | [`GardenerWalker`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GardenerWalker.cs#L12) |
| תגובות | הציפור באה אל הגנן ומקפצת, וצליל רך עולה בכל חזרה | [`BirdController.React`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/BirdController.cs#L68), [`ChimePlayer`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/ChimePlayer.cs#L8), [`ChimeSynth`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/ChimeSynth.cs#L16) |
| מסך | מונה, הוראה לתנועה הבאה, כפתור "עשיתי", הודעת ההגעה | [`GardenHud`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GardenHud.cs#L11) |

**למה בלי פיזיקה?** בגרסה הראשונה הגנן הלך עם `CharacterController`, ועל קרקע משתפלת ה־`isGrounded` מהבהב בין פריימים, מה שגרם לקפיצות. עכשיו אין פיזיקה בהליכה בכלל: מיקום הגנן נקבע ממרחק לאורך השביל, והגובה נלקח מנתוני הקרקע. בהרצה של 600 פריימים סטיית התקן של שינוי הגובה בין פריימים הייתה כ־2 מ"מ, והשינוי בקצב השינוי (חלקות) כ־0.26 מ"מ.

## איך נבנה העולם

הפיתוח הוא בצנרת של שישה שלבים, וכל שלב הוא רכיב קטן עם אחריות אחת. כל התהליך מורץ ב־[`GardenBootstrap.Generate`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GardenBootstrap.cs#L92).

| שלב | מה עושה | איפה בקוד |
|---|---|---|
| 1 | **גבעות והרים אקראיים.** רעש פרלין (Perlin) בכמה שכבות, מוזרע בגרעין (seed) כך שאותו גרעין נותן אותה גינה. טבעת הרים גבוהה לאורך השוליים סוגרת את הגינה | [`HeightmapGenerator.Generate`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L11), [`Fbm`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L38), [`MountainRing`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/HeightmapGenerator.cs#L56) |
| 2 | **חיפוש מסלול.** המפה מוקטנת לרשת גסה (33 על 33) ועליה רץ אלגוריתם A*. מעבר בין תאים מותר רק אם העלייה קטנה מהמגבלה, וקטעים תלולים יותר יקרים יותר, כך שהמסלול עוקף גבעות. אם אין מסלול, המגבלה מתרופפת בהדרגה | [`GridPathfinder.Search`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GridPathfinder.cs#L56), [`FindPathRelaxing`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GridPathfinder.cs#L43), [`MinHeap`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/MinHeap.cs#L6) |
| 3 | **החלקת המסלול.** חיתוך פינות של צ'יקין (Chaikin) הופך את הצעדים החדים לקו עגול | [`PathSmoother.Chaikin`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathSmoother.cs#L16) |
| 4 | **חציבת השביל.** לאורך המסלול האדמה נשטחת לרצועה שעולה בעדינות, ובצדדיה היא נמהלת חזרה בגבעות בעזרת `SmoothStep`. נוצרת גם מסכה של השביל. משטחי כניסה והגעה מיושרים בעיגול | [`PathCarver.Carve`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathCarver.cs#L15), [`FlattenDisc`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PathCarver.cs#L65) |
| 5 | **צביעת הקרקע.** שביל במקום החצוב, סלע בשיפוע תלול או בגובה רב, ודשא בשאר המקומות | [`SplatMapBuilder.Build`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/SplatMapBuilder.cs#L16) |
| 6 | **פיזור עצמים אקראי.** עצים, שיחים, סלעים ופרחים. כל מיקום נבדק מול גובה, שיפוע, מרווח מעצמים אחרים והמסכה של השביל, כדי שדבר לא יצמח על השביל. פרחים נוטים לצמוח לצד השביל | [`PropPlacer.Place`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PropPlacer.cs#L38), [`IsAllowed`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/PropPlacer.cs#L106) |

אחר כך נוצר ה־`Terrain` ב־[`TerrainFactory.Create`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/TerrainFactory.cs#L9), והשער, ערוגת הפרחים, הגנן והציפור מוצבים במקומם, והשביל מחולק לנקודות עצירה.

### הציפור (מכונת מצבים)

הציפור צופית מנוהלת ב־[`BirdStateMachine.Tick`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/BirdStateMachine.cs#L32), מחלקה טהורה בלי אובייקטים של Unity, ולכן קל לבדוק אותה:

`Idle` (יושבת) ← `Wander` (טיול קצר) ← `FollowPlayer` (באה אל הגנן כשהוא קרוב) ← `Rest` (נחה אחרי זמן ארוך)

היא לא עוזבת את הגינה, ואין בה שום דבר שמעניש את השחקנית. את התנועה וההנפשה עושה [`BirdController`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/BirdController.cs#L10).

## מבנה הקוד

| תיקייה | תפקיד |
|---|---|
| `Assets/Garden/Core` | אלגוריתמים טהורים, בלי `MonoBehaviour` (אסמבלי `Garden.Core`). אפשר לבדוק אותם ביחידות |
| `Assets/Garden/FaceInput` | המצלמה, זיהוי הפנים ומקור החזרות, מועתקים מ־OralQuest (אסמבלי `Garden.FaceInput`) |
| `Assets/Garden/Models/FaceTracking` | שלושת מודלי ה־ONNX וקובץ העוגנים של זיהוי הפנים |
| `Assets/Garden/Runtime` | רכיבי Unity קטנים שמריצים את האלגוריתמים: [`TerrainFactory`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/TerrainFactory.cs#L7), [`PropSpawner`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/PropSpawner.cs#L8), [`FollowCamera`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/FollowCamera.cs#L9), [`GoalBed`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Runtime/GoalBed.cs#L7) ועוד |
| `Assets/Garden/Editor` | כלי עריכה: בניית העצמים והסצנה, ובניית WebGL. לא נכללים במשחק |
| `Assets/Garden/Tests/EditMode` | בדיקות יחידה |

כל רכיב עושה דבר אחד, והרכיבים מתקשרים באירועים (למשל `OralMovementDetector.MovementCompleted`, `GoalBed.Reached` ו־`GardenHud.ManualRepetitionRequested`) ולא דרך סינגלטונים.

### כל ההגדרות ניתנות לשינוי ב־Unity

אין בקוד האלגוריתמים מספרים קבועים של העולם. כל ההגדרות נמצאות במחלקות הגדרה ([`GardenSettings.cs`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/GardenSettings.cs#L11)) ונחשפות ב־Inspector של האובייקט `Garden Bootstrap`: גודל הקרקע, תדירות הגבעות, גובה ההרים, רוחב השביל, מגבלת השיפוע, כמות העצמים ומרווחיהם, מספר החזרות עד הערוגה ועוד. ערכי הסף של התרגיל נמצאים ב־[`RepetitionThresholds`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Core/RepetitionSequence.cs#L11) ונקבעים בידי הקלינאית. מהירות ההליכה, ההאצה ותגובת הציפור נחשפות ברכיבים `Gardener` ו־`Bird`. מעט ערכים נשארו קבועים בקוד, כשהם נובעים מהמתמטיקה עצמה (למשל `NearPoint = 0.25` בחיתוך פינות).

## בדיקות יחידה

95 בדיקות EditMode, שכולן עוברות, מכסות את הרכיבים הלא־טריוויאליים:

| רכיב | קובץ הבדיקות |
|---|---|
| מחולל הגבעות (אותו גרעין ← אותו עולם, טווח הערכים, השוליים גבוהים מהמרכז) | [`HeightmapGeneratorTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/HeightmapGeneratorTests.cs#L6) |
| חיפוש המסלול (קיים מסלול, קיר חוסם, מעבר בפער, מגבלת העלייה, התרופפות), ערימת המינימום | [`GridPathfinderTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/GridPathfinderTests.cs#L8) |
| חציבת השביל, יישור משטח, החלקה | [`PathCarverTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/PathCarverTests.cs#L8) |
| פיזור העצמים (לא על השביל, אותו גרעין, מרווחים, אזורי איסור, גבהים) | [`PropPlacerTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/PropPlacerTests.cs#L8) |
| מכונת המצבים של הציפור | [`BirdStateMachineTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/BirdAndLayoutTests.cs#L7) |
| מיקום השער והערוגה | [`GardenLayoutPlannerTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/BirdAndLayoutTests.cs#L113) |
| צביעת הקרקע, הקטנת הרשת, שיפוע, תנועה יחסית למצלמה | [`SplatMapBuilderTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/SplatAndHelpersTests.cs#L8) |
| רצף התרגיל (פתיחה ואז כיווץ, איבוד פנים, ערכי סף) | [`RepetitionSequenceTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/RepetitionSequenceTests.cs#L6) |
| חלוקת השביל לנקודות עצירה | [`RoutePathTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/JourneyTests.cs#L9) |
| התקדמות והגעה אחרי N חזרות | [`JourneyProgressTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/JourneyTests.cs#L101) |
| הצליל הרך | [`ChimeSynthTests`](https://github.com/AdiPlatzky/OralQuest-Garden-3D/blob/main/Assets/Garden/Tests/EditMode/JourneyTests.cs#L172) |

הרצה: ב־Unity, `Window > General > Test Runner`, לשונית `EditMode`, ולחיצה על `Run All`. או משורת הפקודה:

```
Unity.exe -batchmode -projectPath <נתיב הפרויקט> -runTests -testPlatform EditMode -testResults results.xml
```

## הרצת הפרויקט

1. פותחים את התיקייה ב־Unity **6000.6.7f1** (מנוע Built-in, החבילות `ugui`, `test-framework` ו־`com.unity.ai.inference` לזיהוי הפנים).
2. פותחים את הסצנה `Assets/Scenes/Garden.unity` ולוחצים על Play.
3. אם צריך לבנות את העצמים והסצנה מחדש: בתפריט `Garden > Build Scene`. לבניית גרסת אינטרנט: `Garden > Build WebGL`.

כל העצמים (עצים, פרחים, שער, דמות, ציפור) נבנו מצורות בסיסיות של Unity, והמרקמים והצליל נוצרו בקוד, כך שאין בפרויקט נכסי אמנות חיצוניים. הגופן David Libre בשימוש תחת רישיון OFL (ראו `Assets/Garden/Fonts/OFL.txt`).

## מגבלות ידועות

- זיהוי הפנים נבדק ב־OralQuest במצלמה אמיתית. כאן נבדקו בהרצה אוטומטית רק הדיווח הידני והתקדמות הגנן; זיהוי הפה עצמו לא נבדק מחדש בפרויקט הזה.
- הפרויקט נבדק ב־95 בדיקות יחידה, בהרצה אוטומטית ב־Unity (שמונה חזרות עד ההגעה, חזרה נוספת שמתעלמים ממנה, יצירה חוזרת של גינה) ובבניית ה־WebGL בדפדפן Chrome.
- בדפדפן הטעינה הראשונה לוקחת כחצי דקה, כי המודלים נטענים. ויש רק שליטה במקלדת ובעכבר, ללא מגע.

## שימוש ב־AI

הפרויקט נבנה בעזרת Claude Code (Anthropic): הקוד, הבדיקות וה־README נכתבו בשיתוף איתו, על בסיס החלטות העיצוב של המגישה (גינה כנושא, עולם תלת־ממדי בגלל שהמשחק דו־ממדי, והתרגיל הרפואי כמנוע המשחק). הקוד של המצלמה, זיהוי הפנים ורצף התרגיל הועתק מ־OralQuest. הקוד נבדק בבדיקות היחידה, בהרצה אוטומטית של הסצנה ובצילומי מסך שנבחנו ידנית.

</div>
