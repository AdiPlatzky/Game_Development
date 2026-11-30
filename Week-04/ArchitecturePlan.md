# OralQuest – תרשים תכנון מקורי למטלה 4

התרשים נוצר לפני השלמת הפיזיקה.

```mermaid
classDiagram
    FaceLandmarkDetector --> DeviceCameraController : reads frames
    OralMovementDetector --> FaceLandmarkDetector : reads scores
    OralMovementDetector ..> DustSpawner : MovementCompleted
    DustSpawner --> WindMover : creates and initializes
    WindMover ..> DustSpawner : completion callback
    DustSpawner ..> CluePresenter : ClueRevealed
    DustSpawner ..> PuzzleManager : Completed
    PuzzleManager ..> PuzzleView : PuzzleAvailable, WrongAnswer
    PuzzleView --> PuzzleManager : ChooseDrawer
    PuzzleManager --> GameManager : CompleteLevel
    VictoryScreen --> GameManager : reads results
```

חצים רציפים מציגים תלויות וקריאות לפונקציות. חצים מקווקווים מציגים הודעות מהשולח למקבל. תכננתי להפריד בין תצוגה לחוקי המשחק ולהוסיף את הפיזיקה בשלב נפרד.
