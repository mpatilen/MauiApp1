# Architecture Overview - Personal Hub

## Visual Guide to MAUI Application Structure

**Purpose:** Understand the complete application architecture at a glance

---

## 🏛️ High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                        USER INTERFACE                        │
│                         (XAML Views)                         │
│  ┌─────────┬─────────┬─────────┬──────────┬───────┬──────┐ │
│  │ Tasks   │ Notes   │ Weather │ Settings │ Voice │ Stats│ │
│  └─────────┴─────────┴─────────┴──────────┴───────┴──────┘ │
└──────────────────────────┬──────────────────────────────────┘
                           │ Data Binding
┌──────────────────────────▼──────────────────────────────────┐
│                      VIEW MODELS                             │
│                    (Business Logic)                          │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  INotifyPropertyChanged | Commands | State Management  │ │
│  └────────────────────────────────────────────────────────┘ │
└──────────────────────────┬──────────────────────────────────┘
                           │ Service Calls
┌──────────────────────────▼──────────────────────────────────┐
│                     SERVICES LAYER                           │
│  ┌──────────────┬───────────────┬───────────────────────┐  │
│  │ Repositories │ API Services  │ Platform Services     │  │
│  │ (Database)   │ (HTTP/REST)   │ (Camera/Audio/GPS)    │  │
│  └──────────────┴───────────────┴───────────────────────┘  │
└──────────────────────────┬──────────────────────────────────┘
                           │
       ┌───────────────────┼───────────────────┐
       │                   │                   │
┌──────▼───────┐  ┌────────▼────────┐  ┌──────▼────────┐
│   SQLite     │  │   HTTP APIs     │  │  Device APIs  │
│   Database   │  │   (Weather)     │  │  (Native)     │
└──────────────┘  └─────────────────┘  └───────────────┘
```

---

## 📂 Detailed Folder Structure

```
PersonalHub/
│
├── 📄 README.md                           ← Project overview
├── 📄 PROJECT_ROADMAP.md                  ← Implementation guide
├── 📄 LEARNING_CONCEPTS_MAP.md            ← Concept reference
├── 📄 QUICK_START_GUIDE.md                ← Getting started
├── 📄 ARCHITECTURE_OVERVIEW.md            ← This file
│
└── 📁 MauiApp1/                           ← Main application
    │
    ├── 📁 Models/                         ← Data entities (POCOs)
    │   ├── TodoTask.cs                    • Task data structure
    │   ├── Note.cs                        • Note with image
    │   ├── WeatherData.cs                 • Weather response
    │   ├── UserProfile.cs                 • User info
    │   ├── VoiceMemo.cs                   • Audio recording
    │   └── DashboardStatistics.cs         • Computed stats
    │
    ├── 📁 ViewModels/                     ← Business logic (MVVM)
    │   ├── 📁 Base/
    │   │   └── BaseViewModel.cs           • Common VM functionality
    │   ├── 📁 Tasks/
    │   │   ├── TaskListViewModel.cs       • Tasks list logic
    │   │   └── TaskDetailViewModel.cs     • Single task edit
    │   ├── 📁 Notes/
    │   │   ├── NoteListViewModel.cs
    │   │   └── NoteDetailViewModel.cs
    │   ├── 📁 Weather/
    │   │   └── WeatherViewModel.cs
    │   ├── 📁 Settings/
    │   │   └── SettingsViewModel.cs
    │   ├── 📁 Voice/
    │   │   ├── VoiceMemoListViewModel.cs
    │   │   └── RecordMemoViewModel.cs
    │   └── 📁 Dashboard/
    │       └── DashboardViewModel.cs
    │
    ├── 📁 Views/                          ← UI Pages (XAML)
    │   ├── 📁 Tasks/
    │   │   ├── TaskListPage.xaml          • Tasks list UI
    │   │   ├── TaskListPage.xaml.cs       • Code-behind
    │   │   ├── TaskDetailPage.xaml        • Task editor UI
    │   │   └── TaskDetailPage.xaml.cs
    │   ├── 📁 Notes/
    │   │   ├── NoteListPage.xaml
    │   │   ├── NoteListPage.xaml.cs
    │   │   ├── NoteDetailPage.xaml
    │   │   └── NoteDetailPage.xaml.cs
    │   ├── 📁 Weather/
    │   │   ├── WeatherPage.xaml
    │   │   └── WeatherPage.xaml.cs
    │   ├── 📁 Settings/
    │   │   ├── SettingsPage.xaml
    │   │   └── SettingsPage.xaml.cs
    │   ├── 📁 Voice/
    │   │   ├── VoiceMemoListPage.xaml
    │   │   ├── VoiceMemoListPage.xaml.cs
    │   │   ├── RecordMemoPage.xaml
    │   │   └── RecordMemoPage.xaml.cs
    │   └── 📁 Dashboard/
    │       ├── DashboardPage.xaml
    │       └── DashboardPage.xaml.cs
    │
    ├── 📁 Services/                       ← Business services
    │   ├── 📁 Interfaces/
    │   │   ├── ITaskRepository.cs         • Task CRUD interface
    │   │   ├── INoteRepository.cs         • Note CRUD interface
    │   │   ├── IVoiceMemoRepository.cs    • Voice CRUD interface
    │   │   ├── IWeatherService.cs         • Weather API interface
    │   │   ├── ILocationService.cs        • GPS interface
    │   │   ├── IMediaService.cs           • Camera interface
    │   │   ├── IAudioRecorderService.cs   • Audio record interface
    │   │   ├── IAudioPlayerService.cs     • Audio play interface
    │   │   ├── IPreferencesService.cs     • Settings interface
    │   │   ├── IThemeService.cs           • Theme interface
    │   │   ├── IFileStorageService.cs     • File system interface
    │   │   └── IStatisticsService.cs      • Stats interface
    │   │
    │   ├── 📁 Database/
    │   │   ├── AppDbContext.cs            • EF Core context
    │   │   └── DatabaseService.cs         • DB initialization
    │   │
    │   ├── TaskRepository.cs              • Task CRUD impl
    │   ├── NoteRepository.cs              • Note CRUD impl
    │   ├── VoiceMemoRepository.cs         • Voice CRUD impl
    │   ├── WeatherService.cs              • HTTP weather API
    │   ├── LocationService.cs             • GPS implementation
    │   ├── MediaService.cs                • Camera/gallery impl
    │   ├── PreferencesService.cs          • Settings storage
    │   ├── ThemeService.cs                • Theme switching
    │   ├── FileStorageService.cs          • File operations
    │   └── StatisticsService.cs           • Stats calculations
    │
    ├── 📁 Converters/                     ← Value converters
    │   ├── BoolToColorConverter.cs        • bool → Color
    │   ├── BoolToIconConverter.cs         • bool → Icon name
    │   ├── DateTimeConverter.cs           • Date formatting
    │   ├── PriorityToColorConverter.cs    • Priority → Color
    │   └── InverseBoolConverter.cs        • Negate boolean
    │
    ├── 📁 Behaviors/                      ← Reusable UI behaviors
    │   ├── EmailValidationBehavior.cs     • Email validation
    │   ├── NumericValidationBehavior.cs   • Number validation
    │   └── MaxLengthBehavior.cs           • Max length check
    │
    ├── 📁 Controls/                       ← Custom controls
    │   ├── StatisticCard.xaml             • Stat display card
    │   ├── StatisticCard.xaml.cs          • With BindableProperty
    │   ├── LoadingView.xaml               • Loading indicator
    │   └── LoadingView.xaml.cs
    │
    ├── 📁 Resources/                      ← Assets & styles
    │   ├── 📁 Styles/
    │   │   ├── Colors.xaml                • Color palette
    │   │   ├── Styles.xaml                • Common styles
    │   │   └── DarkTheme.xaml             • Dark mode colors
    │   ├── 📁 Fonts/
    │   │   ├── OpenSans-Regular.ttf
    │   │   └── OpenSans-Semibold.ttf
    │   ├── 📁 Images/
    │   │   ├── app_icon.png
    │   │   ├── task_icon.png
    │   │   ├── note_icon.png
    │   │   └── ... (other icons)
    │   └── 📁 Raw/
    │       └── (any raw assets)
    │
    ├── 📁 Platforms/                      ← Platform-specific code
    │   ├── 📁 Android/
    │   │   ├── AndroidManifest.xml        • Permissions, config
    │   │   ├── MainActivity.cs            • App entry point
    │   │   └── 📁 Services/
    │   │       └── AudioRecorderService.cs • Android audio
    │   ├── 📁 iOS/
    │   │   ├── Info.plist                 • Permissions, config
    │   │   ├── AppDelegate.cs             • App entry point
    │   │   └── 📁 Services/
    │   │       └── AudioRecorderService.cs • iOS audio
    │   └── 📁 Windows/
    │       ├── Package.appxmanifest
    │       └── App.xaml
    │
    ├── 📁 Helpers/                        ← Utilities
    │   ├── Constants.cs                   • App constants
    │   ├── Extensions.cs                  • Extension methods
    │   └── ValidationHelper.cs            • Validation utils
    │
    ├── 📄 App.xaml                        ← App-level resources
    ├── 📄 App.xaml.cs                     ← App lifecycle
    ├── 📄 AppShell.xaml                   ← Navigation shell
    ├── 📄 AppShell.xaml.cs
    ├── 📄 MauiProgram.cs                  ← DI configuration
    └── 📄 GlobalXmlns.cs                  ← XAML namespaces
```

---

## 🔄 MVVM Pattern Flow

### Example: Adding a Task

```
1. USER INTERACTION
   ┌──────────────────────────┐
   │  TaskDetailPage.xaml     │
   │  User fills form         │
   │  Clicks "Save" button    │
   └────────┬─────────────────┘
            │
            │ Command="{Binding SaveCommand}"
            ▼
2. VIEW MODEL
   ┌──────────────────────────┐
   │  TaskDetailViewModel.cs  │
   │  SaveCommand executes    │
   │  Validates input         │
   │  Calls repository        │
   └────────┬─────────────────┘
            │
            │ await _repository.AddAsync(task)
            ▼
3. REPOSITORY
   ┌──────────────────────────┐
   │  TaskRepository.cs       │
   │  Adds to DbContext       │
   │  Saves to database       │
   └────────┬─────────────────┘
            │
            │ await _db.SaveChangesAsync()
            ▼
4. DATABASE
   ┌──────────────────────────┐
   │  SQLite Database         │
   │  Task persisted          │
   └────────┬─────────────────┘
            │
            │ Success
            ▼
5. BACK TO VIEW MODEL
   ┌──────────────────────────┐
   │  TaskDetailViewModel.cs  │
   │  Updates properties      │
   │  INotifyPropertyChanged  │
   └────────┬─────────────────┘
            │
            │ Property changed event
            ▼
6. UI UPDATES
   ┌──────────────────────────┐
   │  TaskListPage.xaml       │
   │  CollectionView updates  │
   │  New task appears        │
   └──────────────────────────┘
```

---

## 🔌 Dependency Injection Setup

**Where:** `MauiProgram.cs`

```csharp
public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();

    builder
        .UseMauiApp<App>()
        .ConfigureFonts(...);

    // DATABASE
    builder.Services.AddSingleton<AppDbContext>();
    builder.Services.AddSingleton<DatabaseService>();

    // REPOSITORIES (Data Access)
    builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
    builder.Services.AddSingleton<INoteRepository, NoteRepository>();
    builder.Services.AddSingleton<IVoiceMemoRepository, VoiceMemoRepository>();

    // SERVICES (Business Logic)
    builder.Services.AddSingleton<IWeatherService, WeatherService>();
    builder.Services.AddSingleton<ILocationService, LocationService>();
    builder.Services.AddSingleton<IMediaService, MediaService>();
    builder.Services.AddSingleton<IPreferencesService, PreferencesService>();
    builder.Services.AddSingleton<IThemeService, ThemeService>();
    builder.Services.AddSingleton<IStatisticsService, StatisticsService>();

    // PLATFORM-SPECIFIC SERVICES
    #if ANDROID
    builder.Services.AddSingleton<IAudioRecorderService,
        Platforms.Android.AudioRecorderService>();
    #elif IOS
    builder.Services.AddSingleton<IAudioRecorderService,
        Platforms.iOS.AudioRecorderService>();
    #endif

    // VIEW MODELS
    builder.Services.AddTransient<TaskListViewModel>();
    builder.Services.AddTransient<TaskDetailViewModel>();
    builder.Services.AddTransient<NoteListViewModel>();
    builder.Services.AddTransient<NoteDetailViewModel>();
    builder.Services.AddTransient<WeatherViewModel>();
    builder.Services.AddTransient<SettingsViewModel>();
    builder.Services.AddTransient<VoiceMemoListViewModel>();
    builder.Services.AddTransient<RecordMemoViewModel>();
    builder.Services.AddTransient<DashboardViewModel>();

    // VIEWS (Pages)
    builder.Services.AddTransient<TaskListPage>();
    builder.Services.AddTransient<TaskDetailPage>();
    builder.Services.AddTransient<NoteListPage>();
    builder.Services.AddTransient<NoteDetailPage>();
    builder.Services.AddTransient<WeatherPage>();
    builder.Services.AddTransient<SettingsPage>();
    builder.Services.AddTransient<VoiceMemoListPage>();
    builder.Services.AddTransient<RecordMemoPage>();
    builder.Services.AddTransient<DashboardPage>();

    return builder.Build();
}
```

**Service Lifetimes:**

- **Singleton:** One instance for app lifetime (services, repositories)
- **Transient:** New instance every time requested (views, viewmodels)

---

## 🧭 Navigation Architecture

**Where:** `AppShell.xaml`

```xml
<Shell>
    <TabBar>
        <!-- Tasks Tab -->
        <Tab Title="Tasks" Icon="task_icon.png">
            <ShellContent
                Route="tasks"
                ContentTemplate="{DataTemplate views:TaskListPage}" />
        </Tab>

        <!-- Notes Tab -->
        <Tab Title="Notes" Icon="note_icon.png">
            <ShellContent
                Route="notes"
                ContentTemplate="{DataTemplate views:NoteListPage}" />
        </Tab>

        <!-- Weather Tab -->
        <Tab Title="Weather" Icon="weather_icon.png">
            <ShellContent
                Route="weather"
                ContentTemplate="{DataTemplate views:WeatherPage}" />
        </Tab>

        <!-- Settings Tab -->
        <Tab Title="Settings" Icon="settings_icon.png">
            <ShellContent
                Route="settings"
                ContentTemplate="{DataTemplate views:SettingsPage}" />
        </Tab>
    </TabBar>

    <!-- Flyout Menu (Optional) -->
    <FlyoutItem Title="Voice Memos" Icon="mic_icon.png">
        <ShellContent
            Route="voicememos"
            ContentTemplate="{DataTemplate views:VoiceMemoListPage}" />
    </FlyoutItem>

    <FlyoutItem Title="Dashboard" Icon="chart_icon.png">
        <ShellContent
            Route="dashboard"
            ContentTemplate="{DataTemplate views:DashboardPage}" />
    </FlyoutItem>
</Shell>
```

**Navigation Routes:**

```
/tasks                    → Task List
/tasks/detail?id=5        → Task Detail
/notes                    → Note List
/notes/detail?id=10       → Note Detail
/weather                  → Weather
/settings                 → Settings
/voicememos               → Voice Memos List
/voicememos/record        → Record Voice Memo
/dashboard                → Statistics Dashboard
```

---

## 📊 Data Flow Diagrams

### Task Management Flow

```
┌─────────────┐     ┌──────────────────┐     ┌─────────────┐
│  TaskList   │────▶│  TaskDetail      │────▶│   SQLite    │
│  Page       │     │  ViewModel       │     │  Database   │
│             │◀────│  (Add/Edit)      │◀────│             │
└─────────────┘     └──────────────────┘     └─────────────┘
      │                                              │
      │                                              │
      └──────────────────────────────────────────────┘
              ObservableCollection auto-updates
```

### Weather Data Flow

```
┌─────────────┐     ┌──────────────────┐     ┌─────────────┐
│  Weather    │────▶│  WeatherService  │────▶│   Weather   │
│  Page       │     │  (HTTP Client)   │     │     API     │
│             │◀────│                  │◀────│  (External) │
└─────────────┘     └──────────────────┘     └─────────────┘
      │                      │
      │                      ▼
      │              ┌──────────────┐
      │              │  Local Cache │
      └──────────────│  (Offline)   │
                     └──────────────┘
```

### Media Capture Flow

```
┌─────────────┐     ┌──────────────────┐     ┌─────────────┐
│  NoteDetail │────▶│  MediaService    │────▶│   Camera    │
│  Page       │     │  (Permissions)   │     │   Device    │
│             │◀────│                  │◀────│    API      │
└─────────────┘     └──────────────────┘     └─────────────┘
      │                      │
      │                      ▼
      │              ┌──────────────┐
      └──────────────│  File System │
                     │  (Local)     │
                     └──────────────┘
```

---

## 🎨 UI Component Hierarchy

### Task List Page Example

```
TaskListPage (ContentPage)
└── Grid
    ├── SearchBar (filter tasks)
    ├── HorizontalStackLayout (filter buttons)
    │   ├── Button ("All")
    │   ├── Button ("Active")
    │   └── Button ("Completed")
    ├── CollectionView (task list)
    │   └── ItemTemplate
    │       └── SwipeView
    │           ├── RightItems (SwipeItem: Delete)
    │           └── Grid (task card)
    │               ├── CheckBox (complete toggle)
    │               ├── VerticalStackLayout
    │               │   ├── Label (title)
    │               │   └── Label (due date)
    │               └── Image (priority icon)
    └── Button (FAB: Add Task)
```

---

## 🔐 Cross-Cutting Concerns

### Security & Permissions

```
Location Permission
├── Android: ACCESS_FINE_LOCATION
└── iOS: NSLocationWhenInUseUsageDescription

Camera Permission
├── Android: CAMERA
└── iOS: NSCameraUsageDescription

Microphone Permission
├── Android: RECORD_AUDIO
└── iOS: NSMicrophoneUsageDescription

Storage Permission
├── Android: READ/WRITE_EXTERNAL_STORAGE
└── iOS: NSPhotoLibraryUsageDescription
```

### Error Handling Strategy

```
Try-Catch Blocks
    ↓
Service Level (log error)
    ↓
ViewModel Level (set error state)
    ↓
View Level (display user message)
    ↓
User Notification (Alert/Toast)
```

### State Management

```
Loading State
├── IsLoading (bool)
├── LoadingMessage (string)
└── ActivityIndicator visibility

Data State
├── HasData (bool)
├── IsEmpty (bool)
└── Collection count

Error State
├── HasError (bool)
├── ErrorMessage (string)
└── Error display visibility
```

---

## 🧪 Testing Architecture

```
Unit Tests
├── ViewModels (business logic)
│   ├── Test commands
│   ├── Test property changes
│   └── Test validation
├── Services (data operations)
│   ├── Test CRUD operations
│   ├── Test API calls (mocked)
│   └── Test calculations
└── Converters (value conversion)
    └── Test conversion logic

Integration Tests
├── Repository + Database
│   └── Test actual DB operations
└── Services + HTTP
    └── Test API integration

UI Tests (Optional)
└── Appium / Xamarin.UITest
    └── Test user flows
```

---

## 📦 Package Dependencies

```
NuGet Packages
├── CommunityToolkit.Mvvm              (MVVM helpers)
├── Microsoft.EntityFrameworkCore      (ORM)
├── Microsoft.EntityFrameworkCore.Sqlite (SQLite provider)
├── sqlite-net-pcl                     (SQLite access)
├── Newtonsoft.Json                    (JSON parsing)
├── LiveChartsCore.SkiaSharpView.Maui  (Charts)
├── Plugin.Maui.Audio                  (Audio playback)
└── Microsoft.Extensions.Logging.Debug (Logging)
```

---

## 🔄 Application Lifecycle

```
App Start
    ↓
MauiProgram.CreateMauiApp()
    ↓
Register Services (DI)
    ↓
Initialize Database
    ↓
App.xaml.cs → CreateWindow()
    ↓
AppShell.xaml loads
    ↓
First tab (TaskListPage) appears
    ↓
OnAppearing() lifecycle method
    ↓
ViewModel.LoadDataAsync()
    ↓
UI displays with data
    ↓
User interacts...
    ↓
App goes to background
    ↓
OnDisappearing() lifecycle method
    ↓
Save state if needed
```

---

## 🎯 Key Design Patterns Used

| Pattern                  | Where Used             | Purpose                      |
| ------------------------ | ---------------------- | ---------------------------- |
| **MVVM**                 | Throughout             | Separation of UI and logic   |
| **Repository**           | Data access            | Abstract database operations |
| **Dependency Injection** | MauiProgram.cs         | Loose coupling, testability  |
| **Singleton**            | Services               | Single instance for app      |
| **Observer**             | INotifyPropertyChanged | UI updates on data change    |
| **Command**              | Button bindings        | Encapsulate actions          |
| **Factory**              | View creation          | Create views via DI          |
| **Strategy**             | Platform services      | Different impl per platform  |

---

## 📱 Platform-Specific Implementations

```
Interface: IAudioRecorderService
    ↓
    ├── Android Implementation
    │   ├── Uses MediaRecorder
    │   ├── Handles audio focus
    │   └── Saves to app storage
    │
    └── iOS Implementation
        ├── Uses AVFoundation
        ├── Configures audio session
        └── Saves to documents directory

Registration in DI:
    #if ANDROID
        services.Add<IAudioRecorderService, AndroidImpl>()
    #elif IOS
        services.Add<IAudioRecorderService, iOSImpl>()
    #endif
```

---

## 🔍 Code Organization Principles

### Separation of Concerns

- **Views:** Only UI markup, no business logic
- **ViewModels:** Business logic, no UI code
- **Services:** Reusable business operations
- **Repositories:** Data access only
- **Models:** Data structures only

### Single Responsibility

- Each class has one primary purpose
- Small, focused methods
- Clear naming conventions

### Don't Repeat Yourself (DRY)

- BaseViewModel for common functionality
- Value converters for reusable transformations
- Extension methods for common operations
- Custom controls for repeated UI patterns

---

## 🚀 Performance Considerations

### Database

- Use async operations (avoid blocking UI)
- Index frequently queried columns
- Batch operations when possible
- Implement caching for expensive queries

### UI

- Virtualize long lists (CollectionView does this)
- Lazy load images
- Avoid complex layouts in CollectionView items
- Use CompiledBinding for better performance

### Memory

- Dispose resources properly (IDisposable)
- Unsubscribe from events
- Weak references for event handlers
- Clear large collections when not needed

---

## 📖 How This Architecture Maps to React

| MAUI Layer       | React Equivalent     | Purpose         |
| ---------------- | -------------------- | --------------- |
| **View (XAML)**  | Component JSX        | UI markup       |
| **ViewModel**    | Custom Hook + State  | Logic & state   |
| **Model**        | TypeScript Interface | Data shape      |
| **Repository**   | API Service          | Data operations |
| **Service**      | Utility Functions    | Business logic  |
| **DI Container** | Context Providers    | Share services  |
| **Navigation**   | React Router         | Routing         |
| **Data Binding** | useState + props     | State sync      |
| **Commands**     | Event Handlers       | User actions    |

---

## ✅ Architecture Checklist

After building the app, you should understand:

- [ ] How MVVM separates concerns
- [ ] How data binding connects View to ViewModel
- [ ] How DI provides services to ViewModels
- [ ] How repositories abstract data access
- [ ] How platform services handle native APIs
- [ ] How navigation works with Shell
- [ ] How the app lifecycle flows
- [ ] How to organize code into layers
- [ ] How to test each layer independently
- [ ] How this maps to your React experience

---

## 🎓 Next Steps

Now that you understand the architecture:

1. **Read:** [PROJECT_ROADMAP.md](./PROJECT_ROADMAP.md) for implementation details
2. **Reference:** [LEARNING_CONCEPTS_MAP.md](./LEARNING_CONCEPTS_MAP.md) for concepts
3. **Start:** [QUICK_START_GUIDE.md](./QUICK_START_GUIDE.md) to begin building

---

**Last Updated:** October 30, 2025  
**Version:** 1.0  
**Purpose:** Architectural understanding and system design reference
