# MAUI Learning Concepts Map
## Complete Reference Guide: What You'll Learn in Each Section

**Purpose:** This document maps every MAUI, C#, and XAML concept to specific project sections, helping you understand what you're learning and where to find examples in the codebase.

---

## 📋 How to Use This Document

1. **During Development:** Check which concepts you're about to learn
2. **For Review:** Find examples of specific concepts in the codebase
3. **For Future Projects:** Quick reference for "where did I use X?"
4. **For Interviews:** Demonstrate comprehensive MAUI knowledge

---

## 🎯 MAUI Core Concepts Coverage Matrix

| Concept | Phase 1 | Phase 2 | Phase 3 | Phase 4 | Phase 5 | Phase 6 |
|---------|---------|---------|---------|---------|---------|---------|
| XAML Layouts | ✅ Core | ✅ Advanced | ⭐ Complex | ⚡ Forms | 🎨 Custom | 📊 Grid |
| Data Binding | ✅ Basic | ✅ Two-way | ⭐ Dynamic | ⚡ Complex | 🎨 Events | 📊 Charts |
| MVVM Pattern | ✅ Intro | ✅ Practice | ⭐ Advanced | ⚡ Master | 🎨 Expert | 📊 Complex |
| Navigation | ✅ Basic | ✅ Params | ⭐ Modal | ⚡ Routes | 🎨 Tabs | 📊 Deep |
| SQLite | ✅ Core | ✅ Advanced | ⭐ Cache | ⚡ Prefs | 🎨 Files | 📊 Queries |
| Async/Await | ✅ Intro | ✅ Practice | ⭐ Heavy | ⚡ Forms | 🎨 Media | 📊 Compute |
| Permissions | - | ✅ Media | ⭐ Location | - | 🎨 Audio | - |
| Platform APIs | - | ✅ Camera | ⭐ GPS | - | 🎨 Audio | - |

**Legend:**  
✅ Primary learning focus  
⭐ Extended practice  
⚡ Advanced usage  
🎨 Specialized implementation  
📊 Complex scenarios

---

## 📱 SECTION 1: Tasks & Todo Management
### Core MAUI Fundamentals

#### **XAML Concepts**

##### 1. Layout Containers
**Where to Find:** `Views/Tasks/TaskListPage.xaml`

```xml
<!-- Vertical Stack Layout (like flexbox column) -->
<VerticalStackLayout>
  <!-- Content here -->
</VerticalStackLayout>

<!-- Grid Layout (like CSS Grid) -->
<Grid RowDefinitions="Auto,*,Auto" ColumnDefinitions="*,Auto">
  <!-- Rows and columns -->
</Grid>

<!-- Horizontal Stack Layout (like flexbox row) -->
<HorizontalStackLayout Spacing="10">
  <!-- Horizontal items -->
</HorizontalStackLayout>

<!-- Scroll View (for scrollable content) -->
<ScrollView>
  <!-- Long content -->
</ScrollView>
```

**React Native Equivalent:**
- `<VerticalStackLayout>` = `<View style={{flexDirection: 'column'}}>` 
- `<Grid>` = CSS Grid or multiple Views
- `<HorizontalStackLayout>` = `<View style={{flexDirection: 'row'}}>`

---

##### 2. Basic Controls
**Where to Find:** `Views/Tasks/TaskDetailPage.xaml`

```xml
<!-- Label (like <Text>) -->
<Label Text="Task Title" FontSize="18" />

<!-- Entry (like <TextInput>) -->
<Entry Placeholder="Enter task name" Text="{Binding Title}" />

<!-- Editor (like multiline <TextInput>) -->
<Editor Placeholder="Description" Text="{Binding Description}" />

<!-- Button (like <TouchableOpacity>) -->
<Button Text="Save" Command="{Binding SaveCommand}" />

<!-- CheckBox (like checkbox) -->
<CheckBox IsChecked="{Binding IsCompleted}" />

<!-- DatePicker -->
<DatePicker Date="{Binding DueDate}" />

<!-- Picker (like <Picker> or dropdown) -->
<Picker ItemsSource="{Binding Priorities}" SelectedItem="{Binding SelectedPriority}" />
```

**React Native Mapping:**
| MAUI Control | React Native | Purpose |
|--------------|--------------|---------|
| `<Label>` | `<Text>` | Display text |
| `<Entry>` | `<TextInput>` | Single-line input |
| `<Editor>` | `<TextInput multiline>` | Multi-line input |
| `<Button>` | `<TouchableOpacity>` | Clickable button |
| `<CheckBox>` | Custom checkbox | Boolean toggle |

---

##### 3. CollectionView (List Rendering)
**Where to Find:** `Views/Tasks/TaskListPage.xaml`

```xml
<CollectionView ItemsSource="{Binding Tasks}">
  <CollectionView.ItemTemplate>
    <DataTemplate>
      <SwipeView>
        <!-- Swipe actions (like RN's Swipeable) -->
        <SwipeView.RightItems>
          <SwipeItems>
            <SwipeItem Text="Delete" BackgroundColor="Red" 
                       Command="{Binding Source={RelativeSource AncestorType={x:Type viewModels:TaskListViewModel}}, Path=DeleteCommand}"
                       CommandParameter="{Binding .}" />
          </SwipeItems>
        </SwipeView.RightItems>
        
        <!-- Item content -->
        <Grid Padding="10">
          <Label Text="{Binding Title}" />
          <Label Text="{Binding DueDate, StringFormat='{0:MMM dd}'}" />
        </Grid>
      </SwipeView>
    </DataTemplate>
  </CollectionView.ItemTemplate>
</CollectionView>
```

**React Native Equivalent:**
```javascript
// MAUI CollectionView ≈ FlatList
<FlatList
  data={tasks}
  renderItem={({item}) => <TaskItem task={item} />}
  keyExtractor={item => item.id}
/>
```

---

##### 4. Data Binding (Core Concept!)
**Where to Find:** `Views/Tasks/TaskDetailPage.xaml` + `ViewModels/Tasks/TaskDetailViewModel.cs`

**XAML (View):**
```xml
<!-- One-way binding (read-only, like props) -->
<Label Text="{Binding TaskCount}" />

<!-- Two-way binding (read-write, like useState) -->
<Entry Text="{Binding Title, Mode=TwoWay}" />

<!-- Command binding (like onClick) -->
<Button Text="Save" Command="{Binding SaveCommand}" />

<!-- Binding with converter -->
<Label TextColor="{Binding IsCompleted, Converter={StaticResource BoolToColorConverter}}" />
```

**C# (ViewModel):**
```csharp
public class TaskDetailViewModel : INotifyPropertyChanged
{
    private string _title;
    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnPropertyChanged(nameof(Title)); // Notifies UI to update
        }
    }
    
    // Command (like event handler)
    public ICommand SaveCommand { get; }
    
    public TaskDetailViewModel()
    {
        SaveCommand = new Command(async () => await SaveTask());
    }
    
    private async Task SaveTask()
    {
        // Save logic
    }
}
```

**React Equivalent:**
```javascript
// useState for two-way binding
const [title, setTitle] = useState('');

// In JSX
<TextInput 
  value={title} 
  onChangeText={setTitle} 
/>

// Button handler
<TouchableOpacity onPress={saveTask}>
  <Text>Save</Text>
</TouchableOpacity>
```

**Key Difference:** MAUI binding is automatic! No need to manually call `setTitle`. Just set `Title` property and UI updates automatically via `INotifyPropertyChanged`.

---

#### **C# Concepts**

##### 1. Properties with INotifyPropertyChanged
**Where to Find:** `ViewModels/Base/BaseViewModel.cs`

```csharp
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    // Simplified with CommunityToolkit.Mvvm:
    [ObservableProperty]
    private string _title; // Generates Title property with INotifyPropertyChanged
}
```

**Why:** This is how MAUI knows when data changes and needs to update the UI.

**React Equivalent:** 
```javascript
// React's useState does this automatically
const [title, setTitle] = useState('');
```

---

##### 2. Commands (ICommand)
**Where to Find:** `ViewModels/Tasks/TaskListViewModel.cs`

```csharp
// Manual implementation
public ICommand AddTaskCommand { get; }

public TaskListViewModel()
{
    AddTaskCommand = new Command(async () => await AddTask());
}

private async Task AddTask()
{
    // Logic here
}

// OR with CommunityToolkit.Mvvm (simpler!):
[RelayCommand]
private async Task AddTask()
{
    // Logic here - AddTaskCommand auto-generated!
}
```

**React Equivalent:**
```javascript
const addTask = async () => {
  // Logic here
};

<Button onPress={addTask}>Add</Button>
```

---

##### 3. Async/Await
**Where to Find:** `Services/TaskRepository.cs`

```csharp
public async Task<List<TodoTask>> GetAllTasksAsync()
{
    return await _database.Tasks.ToListAsync(); // Waits for DB
}

public async Task AddTaskAsync(TodoTask task)
{
    await _database.Tasks.AddAsync(task);
    await _database.SaveChangesAsync();
}
```

**React Equivalent:**
```javascript
const getAllTasks = async () => {
  return await database.getTasks();
};

const addTask = async (task) => {
  await database.addTask(task);
};
```

**Same syntax!** C# async/await works just like JavaScript.

---

##### 4. LINQ (Query Syntax)
**Where to Find:** `Services/TaskRepository.cs`

```csharp
// Filter completed tasks
var completed = _database.Tasks.Where(t => t.IsCompleted).ToList();

// Order by due date
var upcoming = _database.Tasks.OrderBy(t => t.DueDate).ToList();

// Complex query
var highPriorityActive = _database.Tasks
    .Where(t => !t.IsCompleted && t.Priority == Priority.High)
    .OrderBy(t => t.DueDate)
    .ToList();

// Count
var count = _database.Tasks.Count(t => t.IsCompleted);
```

**React/JS Equivalent:**
```javascript
// Filter
const completed = tasks.filter(t => t.isCompleted);

// Sort
const upcoming = tasks.sort((a, b) => a.dueDate - b.dueDate);

// Complex
const highPriorityActive = tasks
  .filter(t => !t.isCompleted && t.priority === 'High')
  .sort((a, b) => a.dueDate - b.dueDate);

// Count
const count = tasks.filter(t => t.isCompleted).length;
```

**Very similar!** LINQ is like JavaScript array methods with cleaner syntax.

---

#### **MVVM Pattern**

##### Architecture Flow
```
View (XAML)
    ↓ Data Binding
ViewModel (Logic + State)
    ↓ Methods/Services
Model (Data Structure)
    ↓ Repository
Database/API
```

**React Equivalent:**
```
Component (JSX)
    ↓ Props/State
Custom Hook / Context
    ↓ Functions
API Service
    ↓ Fetch
Backend
```

##### File Structure Example
```
Tasks/
├── Models/TodoTask.cs              # Data structure (TypeScript interface)
├── Services/TaskRepository.cs      # Data access (API service)
├── ViewModels/TaskListViewModel.cs # Business logic (custom hook + state)
└── Views/TaskListPage.xaml         # UI (React component)
```

---

#### **Database (SQLite + EF Core)**

##### Setup
**Where to Find:** `Services/Database/AppDbContext.cs`

```csharp
public class AppDbContext : DbContext
{
    public DbSet<TodoTask> Tasks { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.db");
        optionsBuilder.UseSqlite($"Filename={dbPath}");
    }
}
```

**React Native Equivalent:**
```javascript
// Using SQLite or Realm
import SQLite from 'react-native-sqlite-storage';
const db = SQLite.openDatabase({name: 'app.db'});
```

##### Repository Pattern
**Where to Find:** `Services/TaskRepository.cs`

```csharp
public interface ITaskRepository
{
    Task<List<TodoTask>> GetAllAsync();
    Task<TodoTask> GetByIdAsync(int id);
    Task AddAsync(TodoTask task);
    Task UpdateAsync(TodoTask task);
    Task DeleteAsync(int id);
}

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;
    
    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<TodoTask>> GetAllAsync()
    {
        return await _db.Tasks.ToListAsync();
    }
    
    public async Task AddAsync(TodoTask task)
    {
        await _db.Tasks.AddAsync(task);
        await _db.SaveChangesAsync();
    }
}
```

---

#### **Navigation**

##### Shell Navigation
**Where to Find:** `AppShell.xaml`

```xml
<Shell>
  <TabBar>
    <Tab Title="Tasks" Icon="tasks.png">
      <ShellContent ContentTemplate="{DataTemplate views:TaskListPage}" />
    </Tab>
    <Tab Title="Settings" Icon="settings.png">
      <ShellContent ContentTemplate="{DataTemplate views:SettingsPage}" />
    </Tab>
  </TabBar>
</Shell>
```

##### Programmatic Navigation
**Where to Find:** Any ViewModel

```csharp
// Navigate to detail page with parameter
await Shell.Current.GoToAsync($"taskdetail?id={taskId}");

// Navigate back
await Shell.Current.GoToAsync("..");

// Navigate with data
var parameters = new Dictionary<string, object>
{
    { "task", selectedTask }
};
await Shell.Current.GoToAsync("taskdetail", parameters);
```

**React Navigation Equivalent:**
```javascript
// Navigate
navigation.navigate('TaskDetail', { id: taskId });

// Go back
navigation.goBack();

// Navigate with params
navigation.navigate('TaskDetail', { task: selectedTask });
```

---

#### **Dependency Injection**

**Where to Find:** `MauiProgram.cs`

```csharp
public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();
    
    // Register services (like React Context Providers)
    builder.Services.AddSingleton<AppDbContext>();
    builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
    
    // Register ViewModels
    builder.Services.AddTransient<TaskListViewModel>();
    
    // Register Views
    builder.Services.AddTransient<TaskListPage>();
    
    return builder.Build();
}
```

**React Context Equivalent:**
```javascript
<AppProvider>
  <DatabaseProvider>
    <App />
  </DatabaseProvider>
</AppProvider>
```

---

## 📸 SECTION 2: Rich Notes with Media
### File System & Platform APIs

#### **Platform APIs**

##### Media Picker
**Where to Find:** `Services/MediaService.cs`

```csharp
public class MediaService : IMediaService
{
    public async Task<string> TakePhotoAsync()
    {
        // Check permissions first
        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            return null;
            
        // Take photo
        var photo = await MediaPicker.CapturePhotoAsync();
        if (photo == null)
            return null;
            
        // Save to local storage
        var localPath = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);
        using var stream = await photo.OpenReadAsync();
        using var fileStream = File.Create(localPath);
        await stream.CopyToAsync(fileStream);
        
        return localPath;
    }
    
    public async Task<string> PickPhotoAsync()
    {
        var photo = await MediaPicker.PickPhotoAsync();
        // Similar save logic
    }
}
```

**React Native Equivalent:**
```javascript
import {launchCamera, launchImageLibrary} from 'react-native-image-picker';

const takePhoto = async () => {
  const result = await launchCamera();
  return result.assets[0].uri;
};
```

---

##### Permissions Handling
**Where to Find:** `Services/MediaService.cs`

```csharp
// Request permission
var cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();

if (cameraStatus == PermissionStatus.Granted)
{
    // Permission granted
}
else if (cameraStatus == PermissionStatus.Denied)
{
    // Show message to user
    await Shell.Current.DisplayAlert("Permission Denied", 
        "Please enable camera in settings", "OK");
}
```

**Android Manifest:**
```xml
<uses-permission android:name="android.permission.CAMERA" />
<uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE" />
<uses-permission android:name="android.permission.WRITE_EXTERNAL_STORAGE" />
```

**iOS Info.plist:**
```xml
<key>NSCameraUsageDescription</key>
<string>We need camera access to take photos for notes</string>
<key>NSPhotoLibraryUsageDescription</key>
<string>We need photo library access to select images</string>
```

---

#### **File System**

**Where to Find:** `Services/FileStorageService.cs`

```csharp
public class FileStorageService
{
    // App data directory (private to app)
    public string AppDataPath => FileSystem.AppDataDirectory;
    
    // Save file
    public async Task SaveFileAsync(string filename, Stream stream)
    {
        var filePath = Path.Combine(AppDataPath, filename);
        using var fileStream = File.Create(filePath);
        await stream.CopyToAsync(fileStream);
    }
    
    // Read file
    public async Task<byte[]> ReadFileAsync(string filename)
    {
        var filePath = Path.Combine(AppDataPath, filename);
        return await File.ReadAllBytesAsync(filePath);
    }
    
    // Delete file
    public void DeleteFile(string filename)
    {
        var filePath = Path.Combine(AppDataPath, filename);
        if (File.Exists(filePath))
            File.Delete(filePath);
    }
}
```

**React Native Equivalent:**
```javascript
import RNFS from 'react-native-fs';

const saveFile = async (filename, data) => {
  await RNFS.writeFile(`${RNFS.DocumentDirectoryPath}/${filename}`, data);
};
```

---

#### **Image Handling in XAML**

```xml
<!-- Display image from local file -->
<Image Source="{Binding ImagePath}" 
       Aspect="AspectFill" 
       HeightRequest="200" />

<!-- With gesture recognizer (tap to view full screen) -->
<Image Source="{Binding ImagePath}">
  <Image.GestureRecognizers>
    <TapGestureRecognizer Command="{Binding ViewFullImageCommand}" />
  </Image.GestureRecognizers>
</Image>

<!-- Circular image (like profile pic) -->
<Border StrokeShape="RoundRectangle 50" 
        WidthRequest="100" 
        HeightRequest="100">
  <Image Source="{Binding ProfileImage}" Aspect="AspectFill" />
</Border>
```

---

## 🌤️ SECTION 3: Weather Dashboard
### Networking & Location Services

#### **HTTP Client**

**Where to Find:** `Services/WeatherService.cs`

```csharp
public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "your_api_key";
    private const string BaseUrl = "https://api.openweathermap.org/data/2.5";
    
    public WeatherService()
    {
        _httpClient = new HttpClient();
    }
    
    public async Task<WeatherData> GetCurrentWeatherAsync(double lat, double lon)
    {
        try
        {
            var url = $"{BaseUrl}/weather?lat={lat}&lon={lon}&appid={ApiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var weatherData = JsonSerializer.Deserialize<WeatherResponse>(json);
                return MapToWeatherData(weatherData);
            }
            
            return null;
        }
        catch (HttpRequestException ex)
        {
            // Handle network errors
            Debug.WriteLine($"HTTP Error: {ex.Message}");
            return null;
        }
    }
}
```

**React/Fetch Equivalent:**
```javascript
const getWeather = async (lat, lon) => {
  try {
    const response = await fetch(
      `${BASE_URL}/weather?lat=${lat}&lon=${lon}&appid=${API_KEY}`
    );
    const data = await response.json();
    return data;
  } catch (error) {
    console.error(error);
    return null;
  }
};
```

---

#### **JSON Deserialization**

```csharp
// Using System.Text.Json
public class WeatherResponse
{
    [JsonPropertyName("name")]
    public string City { get; set; }
    
    [JsonPropertyName("main")]
    public MainData Main { get; set; }
    
    [JsonPropertyName("weather")]
    public List<WeatherInfo> Weather { get; set; }
}

public class MainData
{
    [JsonPropertyName("temp")]
    public double Temperature { get; set; }
    
    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }
}

// Deserialize
var weatherData = JsonSerializer.Deserialize<WeatherResponse>(jsonString);
```

---

#### **Location Services**

**Where to Find:** `Services/LocationService.cs`

```csharp
public class LocationService : ILocationService
{
    public async Task<Location> GetCurrentLocationAsync()
    {
        try
        {
            // Request permission
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                return null;
            
            // Get location with timeout
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.GetLocationAsync(request);
            
            return location;
        }
        catch (FeatureNotSupportedException)
        {
            // Device doesn't support GPS
        }
        catch (PermissionException)
        {
            // Permission denied
        }
        
        return null;
    }
}
```

**React Native Equivalent:**
```javascript
import Geolocation from '@react-native-community/geolocation';

const getCurrentLocation = () => {
  return new Promise((resolve, reject) => {
    Geolocation.getCurrentPosition(
      position => resolve(position.coords),
      error => reject(error)
    );
  });
};
```

---

#### **Pull to Refresh**

**Where to Find:** `Views/Weather/WeatherPage.xaml`

```xml
<RefreshView IsRefreshing="{Binding IsRefreshing}" 
             Command="{Binding RefreshCommand}">
  <ScrollView>
    <!-- Weather content -->
  </ScrollView>
</RefreshView>
```

**ViewModel:**
```csharp
[ObservableProperty]
private bool _isRefreshing;

[RelayCommand]
private async Task Refresh()
{
    IsRefreshing = true;
    await LoadWeatherData();
    IsRefreshing = false;
}
```

---

#### **Loading States**

```xml
<!-- Activity Indicator -->
<ActivityIndicator IsRunning="{Binding IsLoading}" 
                   IsVisible="{Binding IsLoading}" 
                   Color="Blue" />

<!-- Conditional content display -->
<VerticalStackLayout IsVisible="{Binding IsLoaded}">
  <!-- Show content when loaded -->
</VerticalStackLayout>

<Label Text="Error loading data" 
       IsVisible="{Binding HasError}" 
       TextColor="Red" />
```

---

## ⚙️ SECTION 4: User Profile & Settings
### Forms, Validation & Theming

#### **Complex Forms**

**Where to Find:** `Views/Settings/SettingsPage.xaml`

```xml
<ScrollView>
  <VerticalStackLayout Spacing="20" Padding="20">
    
    <!-- Profile Section -->
    <Label Text="Profile" FontSize="20" FontAttributes="Bold" />
    
    <Entry Placeholder="Name" 
           Text="{Binding Name, Mode=TwoWay}">
      <Entry.Behaviors>
        <toolkit:TextValidationBehavior 
          MinimumLength="2" 
          MaximumLength="50" />
      </Entry.Behaviors>
    </Entry>
    
    <Entry Placeholder="Email" 
           Text="{Binding Email, Mode=TwoWay}" 
           Keyboard="Email">
      <Entry.Behaviors>
        <toolkit:EmailValidationBehavior />
      </Entry.Behaviors>
    </Entry>
    
    <Editor Placeholder="Bio" 
            Text="{Binding Bio, Mode=TwoWay}" 
            HeightRequest="100" />
    
    <!-- Settings Section -->
    <Label Text="Preferences" FontSize="20" FontAttributes="Bold" />
    
    <HorizontalStackLayout Spacing="10">
      <Label Text="Dark Mode" VerticalOptions="Center" />
      <Switch IsToggled="{Binding IsDarkMode, Mode=TwoWay}" 
              OnColor="Green" />
    </HorizontalStackLayout>
    
    <HorizontalStackLayout Spacing="10">
      <Label Text="Notifications" VerticalOptions="Center" />
      <Switch IsToggled="{Binding NotificationsEnabled, Mode=TwoWay}" />
    </HorizontalStackLayout>
    
    <Label Text="Data Refresh Interval (minutes)" />
    <Slider Minimum="5" Maximum="60" 
            Value="{Binding RefreshInterval, Mode=TwoWay}" />
    <Label Text="{Binding RefreshInterval, StringFormat='{0:F0} minutes'}" />
    
    <Label Text="Language" />
    <Picker ItemsSource="{Binding Languages}" 
            SelectedItem="{Binding SelectedLanguage, Mode=TwoWay}" />
    
    <Button Text="Save Profile" 
            Command="{Binding SaveCommand}" 
            IsEnabled="{Binding IsValid}" />
            
  </VerticalStackLayout>
</ScrollView>
```

---

#### **Validation**

**Where to Find:** `ViewModels/Settings/SettingsViewModel.cs`

```csharp
public partial class SettingsViewModel : BaseViewModel
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsValid))]
    private string _name;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsValid))]
    private string _email;
    
    public bool IsValid => ValidateName() && ValidateEmail();
    
    private bool ValidateName()
    {
        return !string.IsNullOrWhiteSpace(Name) && Name.Length >= 2;
    }
    
    private bool ValidateEmail()
    {
        if (string.IsNullOrWhiteSpace(Email))
            return false;
            
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        return emailRegex.IsMatch(Email);
    }
}
```

---

#### **Preferences API**

**Where to Find:** `Services/PreferencesService.cs`

```csharp
public class PreferencesService : IPreferencesService
{
    // Save preference
    public void Set(string key, string value)
    {
        Preferences.Set(key, value);
    }
    
    public void Set(string key, bool value)
    {
        Preferences.Set(key, value);
    }
    
    // Get preference with default
    public string Get(string key, string defaultValue)
    {
        return Preferences.Get(key, defaultValue);
    }
    
    public bool Get(string key, bool defaultValue)
    {
        return Preferences.Get(key, defaultValue);
    }
    
    // Remove preference
    public void Remove(string key)
    {
        Preferences.Remove(key);
    }
    
    // Clear all
    public void Clear()
    {
        Preferences.Clear();
    }
}
```

**React Native Equivalent:**
```javascript
import AsyncStorage from '@react-native-async-storage/async-storage';

const savePreference = async (key, value) => {
  await AsyncStorage.setItem(key, value);
};

const getPreference = async (key, defaultValue) => {
  const value = await AsyncStorage.getItem(key);
  return value ?? defaultValue;
};
```

---

#### **Dynamic Theming**

**Where to Find:** `Resources/Styles/DarkTheme.xaml` & `Services/ThemeService.cs`

**Light Theme (Colors.xaml):**
```xml
<ResourceDictionary>
  <Color x:Key="PrimaryColor">#512BD4</Color>
  <Color x:Key="BackgroundColor">#FFFFFF</Color>
  <Color x:Key="TextColor">#000000</Color>
</ResourceDictionary>
```

**Dark Theme (DarkTheme.xaml):**
```xml
<ResourceDictionary>
  <Color x:Key="PrimaryColor">#8A5FFF</Color>
  <Color x:Key="BackgroundColor">#1E1E1E</Color>
  <Color x:Key="TextColor">#FFFFFF</Color>
</ResourceDictionary>
```

**Theme Service:**
```csharp
public class ThemeService : IThemeService
{
    public void SetTheme(AppTheme theme)
    {
        var mergedDictionaries = Application.Current.Resources.MergedDictionaries;
        mergedDictionaries.Clear();
        
        if (theme == AppTheme.Dark)
        {
            mergedDictionaries.Add(new DarkTheme());
        }
        else
        {
            mergedDictionaries.Add(new LightTheme());
        }
        
        Preferences.Set("app_theme", theme.ToString());
    }
    
    public AppTheme GetTheme()
    {
        var themeName = Preferences.Get("app_theme", "Light");
        return Enum.Parse<AppTheme>(themeName);
    }
}
```

**Usage in ViewModel:**
```csharp
[RelayCommand]
private void ToggleTheme()
{
    var currentTheme = _themeService.GetTheme();
    var newTheme = currentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
    _themeService.SetTheme(newTheme);
    IsDarkMode = newTheme == AppTheme.Dark;
}
```

---

#### **Value Converters**

**Where to Find:** `Converters/BoolToColorConverter.cs`

```csharp
public class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
        {
            return isCompleted ? Colors.Green : Colors.Gray;
        }
        return Colors.Gray;
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
```

**XAML Usage:**
```xml
<!-- Register converter -->
<ContentPage.Resources>
  <converters:BoolToColorConverter x:Key="BoolToColor" />
</ContentPage.Resources>

<!-- Use converter -->
<Label Text="{Binding Title}" 
       TextColor="{Binding IsCompleted, Converter={StaticResource BoolToColor}}" />
```

---

## 🎤 SECTION 5: Voice Memos
### Platform-Specific Code & Audio

#### **Platform-Specific Implementation Pattern**

**Interface (Cross-platform):**
```csharp
// Services/Interfaces/IAudioRecorderService.cs
public interface IAudioRecorderService
{
    Task<bool> StartRecordingAsync(string filePath);
    Task StopRecordingAsync();
    bool IsRecording { get; }
    event EventHandler<double> RecordingTimeUpdated;
}
```

**Android Implementation:**
```csharp
// Platforms/Android/Services/AudioRecorderService.cs
#if ANDROID
using Android.Media;

public class AudioRecorderService : IAudioRecorderService
{
    private MediaRecorder _recorder;
    private bool _isRecording;
    
    public bool IsRecording => _isRecording;
    public event EventHandler<double> RecordingTimeUpdated;
    
    public async Task<bool> StartRecordingAsync(string filePath)
    {
        try
        {
            _recorder = new MediaRecorder();
            _recorder.SetAudioSource(AudioSource.Mic);
            _recorder.SetOutputFormat(OutputFormat.Mpeg4);
            _recorder.SetAudioEncoder(AudioEncoder.Aac);
            _recorder.SetOutputFile(filePath);
            
            _recorder.Prepare();
            _recorder.Start();
            _isRecording = true;
            
            StartTimer();
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Recording failed: {ex.Message}");
            return false;
        }
    }
    
    public async Task StopRecordingAsync()
    {
        if (_recorder != null && _isRecording)
        {
            _recorder.Stop();
            _recorder.Release();
            _recorder = null;
            _isRecording = false;
        }
    }
}
#endif
```

**iOS Implementation:**
```csharp
// Platforms/iOS/Services/AudioRecorderService.cs
#if IOS
using AVFoundation;

public class AudioRecorderService : IAudioRecorderService
{
    private AVAudioRecorder _recorder;
    private bool _isRecording;
    
    public bool IsRecording => _isRecording;
    public event EventHandler<double> RecordingTimeUpdated;
    
    public async Task<bool> StartRecordingAsync(string filePath)
    {
        try
        {
            var audioSession = AVAudioSession.SharedInstance();
            audioSession.SetCategory(AVAudioSessionCategory.Record);
            audioSession.SetActive(true);
            
            var url = NSUrl.FromFilename(filePath);
            var settings = new AudioSettings
            {
                Format = AudioFormatType.MPEG4AAC,
                SampleRate = 44100,
                NumberChannels = 1
            };
            
            _recorder = AVAudioRecorder.Create(url, settings, out var error);
            if (error != null)
            {
                Debug.WriteLine($"Error creating recorder: {error}");
                return false;
            }
            
            _recorder.Record();
            _isRecording = true;
            
            StartTimer();
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Recording failed: {ex.Message}");
            return false;
        }
    }
    
    public async Task StopRecordingAsync()
    {
        if (_recorder != null && _isRecording)
        {
            _recorder.Stop();
            _recorder.Dispose();
            _recorder = null;
            _isRecording = false;
        }
    }
}
#endif
```

**Registration in DI:**
```csharp
// MauiProgram.cs
#if ANDROID
builder.Services.AddSingleton<IAudioRecorderService, Platforms.Android.AudioRecorderService>();
#elif IOS
builder.Services.AddSingleton<IAudioRecorderService, Platforms.iOS.AudioRecorderService>();
#endif
```

---

#### **Audio Playback**

**Using Plugin.Maui.Audio:**
```csharp
public class AudioPlayerService : IAudioPlayerService
{
    private IAudioPlayer _currentPlayer;
    
    public async Task PlayAsync(string filePath)
    {
        if (_currentPlayer != null)
        {
            await StopAsync();
        }
        
        var audioManager = AudioManager.Current;
        var audioStream = File.OpenRead(filePath);
        _currentPlayer = audioManager.CreatePlayer(audioStream);
        _currentPlayer.Play();
    }
    
    public async Task StopAsync()
    {
        if (_currentPlayer != null)
        {
            _currentPlayer.Stop();
            _currentPlayer.Dispose();
            _currentPlayer = null;
        }
    }
    
    public void Pause()
    {
        _currentPlayer?.Pause();
    }
}
```

---

#### **Recording UI with Animation**

**Where to Find:** `Views/Voice/RecordMemoPage.xaml`

```xml
<ContentPage>
  <Grid RowDefinitions="*,Auto,*">
    
    <!-- Timer Display -->
    <Label Text="{Binding RecordingTime, StringFormat='{0:mm\\:ss}'}" 
           Grid.Row="0"
           FontSize="48"
           HorizontalOptions="Center"
           VerticalOptions="End" />
    
    <!-- Record Button with Visual State -->
    <Border Grid.Row="1"
            WidthRequest="100"
            HeightRequest="100"
            StrokeShape="RoundRectangle 50"
            BackgroundColor="Red"
            x:Name="RecordButton">
      <Border.Triggers>
        <DataTrigger TargetType="Border" 
                     Binding="{Binding IsRecording}" 
                     Value="True">
          <Setter Property="BackgroundColor" Value="DarkRed" />
        </DataTrigger>
      </Border.Triggers>
      
      <Border.GestureRecognizers>
        <TapGestureRecognizer Command="{Binding ToggleRecordingCommand}" />
      </Border.GestureRecognizers>
      
      <Label Text="{Binding IsRecording, Converter={StaticResource BoolToRecordIcon}}" 
             FontSize="40"
             HorizontalOptions="Center"
             VerticalOptions="Center" />
    </Border>
    
    <!-- Save/Cancel Buttons -->
    <HorizontalStackLayout Grid.Row="2" 
                           Spacing="20"
                           HorizontalOptions="Center"
                           VerticalOptions="Start"
                           IsVisible="{Binding HasRecording}">
      <Button Text="Save" Command="{Binding SaveCommand}" />
      <Button Text="Cancel" Command="{Binding CancelCommand}" />
    </HorizontalStackLayout>
    
  </Grid>
</ContentPage>
```

---

## 📊 SECTION 6: Statistics Dashboard
### Charts & Advanced Data Binding

#### **LiveCharts Setup**

**Install NuGet:**
```xml
<PackageReference Include="LiveChartsCore.SkiaSharpView.Maui" Version="2.0.0-rc3.3" />
```

**Register in MauiProgram.cs:**
```csharp
builder
    .UseMauiApp<App>()
    .UseSkiaSharp()  // For LiveCharts
    .ConfigureFonts(...);
```

---

#### **Chart Implementation**

**Where to Find:** `Views/Dashboard/DashboardPage.xaml`

```xml
<ContentPage xmlns:lvc="clr-namespace:LiveChartsCore.SkiaSharpView.Maui;assembly=LiveChartsCore.SkiaSharpView.Maui">
  
  <ScrollView>
    <VerticalStackLayout Spacing="20" Padding="20">
      
      <!-- Summary Cards -->
      <Grid ColumnDefinitions="*,*,*" ColumnSpacing="10">
        <Border Grid.Column="0" Stroke="Gray" Padding="10">
          <VerticalStackLayout>
            <Label Text="Total Tasks" FontSize="12" />
            <Label Text="{Binding TotalTasks}" FontSize="24" FontAttributes="Bold" />
          </VerticalStackLayout>
        </Border>
        
        <Border Grid.Column="1" Stroke="Gray" Padding="10">
          <VerticalStackLayout>
            <Label Text="Completed" FontSize="12" />
            <Label Text="{Binding CompletedTasks}" FontSize="24" FontAttributes="Bold" />
          </VerticalStackLayout>
        </Border>
        
        <Border Grid.Column="2" Stroke="Gray" Padding="10">
          <VerticalStackLayout>
            <Label Text="Completion Rate" FontSize="12" />
            <Label Text="{Binding CompletionRate, StringFormat='{0:P0}'}" 
                   FontSize="24" 
                   FontAttributes="Bold" />
          </VerticalStackLayout>
        </Border>
      </Grid>
      
      <!-- Line Chart: Tasks Over Time -->
      <Label Text="Tasks Over Time" FontSize="18" FontAttributes="Bold" />
      <lvc:CartesianChart Series="{Binding TasksOverTimeSeries}"
                          XAxes="{Binding XAxes}"
                          YAxes="{Binding YAxes}"
                          HeightRequest="300" />
      
      <!-- Pie Chart: Priority Distribution -->
      <Label Text="Priority Distribution" FontSize="18" FontAttributes="Bold" />
      <lvc:PieChart Series="{Binding PriorityDistributionSeries}"
                    HeightRequest="300" />
      
      <!-- Bar Chart: Category Breakdown -->
      <Label Text="Tasks by Category" FontSize="18" FontAttributes="Bold" />
      <lvc:CartesianChart Series="{Binding CategorySeries}"
                          XAxes="{Binding CategoryXAxes}"
                          YAxes="{Binding YAxes}"
                          HeightRequest="300" />
      
    </VerticalStackLayout>
  </ScrollView>
  
</ContentPage>
```

---

#### **Chart Data Preparation**

**Where to Find:** `ViewModels/Dashboard/DashboardViewModel.cs`

```csharp
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly ITaskRepository _taskRepository;
    private readonly IStatisticsService _statisticsService;
    
    [ObservableProperty]
    private int _totalTasks;
    
    [ObservableProperty]
    private int _completedTasks;
    
    [ObservableProperty]
    private double _completionRate;
    
    [ObservableProperty]
    private ObservableCollection<ISeries> _tasksOverTimeSeries;
    
    [ObservableProperty]
    private ObservableCollection<ISeries> _priorityDistributionSeries;
    
    public async Task LoadStatisticsAsync()
    {
        var stats = await _statisticsService.GetDashboardStatisticsAsync();
        
        TotalTasks = stats.TotalTasks;
        CompletedTasks = stats.CompletedTasks;
        CompletionRate = stats.CompletionRate;
        
        // Line Chart: Tasks over time
        TasksOverTimeSeries = new ObservableCollection<ISeries>
        {
            new LineSeries<DailyTaskCount>
            {
                Values = stats.TasksOverTime,
                Mapping = (task, index) => new(index, task.Count),
                Fill = null,
                Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 },
                GeometrySize = 5
            }
        };
        
        // Pie Chart: Priority distribution
        PriorityDistributionSeries = new ObservableCollection<ISeries>();
        foreach (var priority in stats.TasksByPriority)
        {
            PriorityDistributionSeries.Add(new PieSeries<int>
            {
                Values = new[] { priority.Value },
                Name = priority.Key,
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 16
            });
        }
    }
}
```

---

#### **Statistics Service with LINQ**

**Where to Find:** `Services/StatisticsService.cs`

```csharp
public class StatisticsService : IStatisticsService
{
    private readonly ITaskRepository _taskRepository;
    
    public async Task<DashboardStatistics> GetDashboardStatisticsAsync()
    {
        var allTasks = await _taskRepository.GetAllAsync();
        
        return new DashboardStatistics
        {
            TotalTasks = allTasks.Count,
            CompletedTasks = allTasks.Count(t => t.IsCompleted),
            CompletionRate = allTasks.Any() 
                ? (double)allTasks.Count(t => t.IsCompleted) / allTasks.Count 
                : 0,
            
            // Group by priority
            TasksByPriority = allTasks
                .GroupBy(t => t.Priority.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            
            // Tasks over last 7 days
            TasksOverTime = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i))
                .Select(date => new DailyTaskCount
                {
                    Date = date,
                    Count = allTasks.Count(t => t.CreatedAt.Date == date)
                })
                .ToList()
        };
    }
}
```

---

#### **Custom Reusable Controls**

**Where to Find:** `Controls/StatisticCard.xaml`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentView xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="PersonalHub.Controls.StatisticCard"
             x:Name="this">
  
  <Border Stroke="Gray" 
          StrokeThickness="1" 
          Padding="15" 
          BackgroundColor="{Binding Source={x:Reference this}, Path=CardColor}">
    <VerticalStackLayout Spacing="5">
      <Label Text="{Binding Source={x:Reference this}, Path=Title}" 
             FontSize="14" 
             TextColor="Gray" />
      <Label Text="{Binding Source={x:Reference this}, Path=Value}" 
             FontSize="32" 
             FontAttributes="Bold" />
      <Label Text="{Binding Source={x:Reference this}, Path=Subtitle}" 
             FontSize="12" 
             TextColor="Gray" />
    </VerticalStackLayout>
  </Border>
  
</ContentView>
```

**Code-behind with BindableProperty:**
```csharp
public partial class StatisticCard : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(StatisticCard), string.Empty);
    
    public static readonly BindableProperty ValueProperty =
        BindableProperty.Create(nameof(Value), typeof(string), typeof(StatisticCard), "0");
    
    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(StatisticCard), string.Empty);
    
    public static readonly BindableProperty CardColorProperty =
        BindableProperty.Create(nameof(CardColor), typeof(Color), typeof(StatisticCard), Colors.White);
    
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    
    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }
    
    public Color CardColor
    {
        get => (Color)GetValue(CardColorProperty);
        set => SetValue(CardColorProperty, value);
    }
    
    public StatisticCard()
    {
        InitializeComponent();
    }
}
```

**Usage:**
```xml
<controls:StatisticCard Title="Total Tasks" 
                        Value="{Binding TotalTasks}" 
                        Subtitle="All time"
                        CardColor="LightBlue" />
```

---

## 🎓 COMPLETE C# CONCEPTS REFERENCE

### **Language Features You'll Master**

#### 1. **Properties**
```csharp
// Auto-property
public string Name { get; set; }

// Property with backing field
private string _title;
public string Title
{
    get => _title;
    set
    {
        _title = value;
        OnPropertyChanged();
    }
}

// Read-only property
public int Count { get; }

// Computed property
public string FullName => $"{FirstName} {LastName}";
```

#### 2. **Async/Await**
```csharp
public async Task<List<TodoTask>> GetTasksAsync()
{
    return await _database.Tasks.ToListAsync();
}

// Multiple async calls
public async Task LoadDataAsync()
{
    var tasks = await GetTasksAsync();
    var notes = await GetNotesAsync();
    // Both complete before continuing
}

// Parallel async
public async Task LoadDataParallelAsync()
{
    var tasksTask = GetTasksAsync();
    var notesTask = GetNotesAsync();
    await Task.WhenAll(tasksTask, notesTask);
    // Both run simultaneously
}
```

#### 3. **LINQ**
```csharp
// Filter
var active = tasks.Where(t => !t.IsCompleted);

// Sort
var sorted = tasks.OrderBy(t => t.DueDate);

// Select (map)
var titles = tasks.Select(t => t.Title);

// GroupBy
var grouped = tasks.GroupBy(t => t.Priority);

// Aggregate
var totalCount = tasks.Count();
var completedCount = tasks.Count(t => t.IsCompleted);
var highPriority = tasks.Where(t => t.Priority == Priority.High);

// Complex chain
var result = tasks
    .Where(t => !t.IsCompleted)
    .OrderBy(t => t.Priority)
    .ThenBy(t => t.DueDate)
    .Take(10)
    .ToList();
```

#### 4. **Interfaces**
```csharp
public interface ITaskRepository
{
    Task<List<TodoTask>> GetAllAsync();
    Task AddAsync(TodoTask task);
}

public class TaskRepository : ITaskRepository
{
    public async Task<List<TodoTask>> GetAllAsync()
    {
        // Implementation
    }
}
```

#### 5. **Generics**
```csharp
public class BaseRepository<T> where T : class
{
    public async Task<List<T>> GetAllAsync()
    {
        return await _db.Set<T>().ToListAsync();
    }
}
```

#### 6. **Events**
```csharp
// Define event
public event EventHandler<double> ProgressChanged;

// Raise event
ProgressChanged?.Invoke(this, currentProgress);

// Subscribe to event
recorder.ProgressChanged += (sender, progress) => 
{
    CurrentProgress = progress;
};
```

#### 7. **Extension Methods**
```csharp
public static class DateTimeExtensions
{
    public static string ToFriendlyString(this DateTime date)
    {
        var diff = DateTime.Now - date;
        if (diff.TotalDays < 1) return "Today";
        if (diff.TotalDays < 2) return "Yesterday";
        return date.ToString("MMM dd, yyyy");
    }
}

// Usage
var friendlyDate = task.CreatedAt.ToFriendlyString();
```

---

## 🗺️ QUICK CONCEPT LOOKUP

### "Where do I find X?"

| Concept | Section | File Location |
|---------|---------|---------------|
| Basic XAML Layouts | Section 1 | `Views/Tasks/TaskListPage.xaml` |
| Data Binding | Section 1 | `Views/Tasks/TaskDetailPage.xaml` |
| MVVM Pattern | Section 1 | `ViewModels/Tasks/TaskListViewModel.cs` |
| SQLite Database | Section 1 | `Services/Database/AppDbContext.cs` |
| Navigation | Section 1 | `AppShell.xaml` + any ViewModel |
| Camera Access | Section 2 | `Services/MediaService.cs` |
| File System | Section 2 | `Services/FileStorageService.cs` |
| Permissions | Section 2 | `Services/MediaService.cs` |
| HTTP Client | Section 3 | `Services/WeatherService.cs` |
| JSON Parsing | Section 3 | `Services/WeatherService.cs` |
| Location Services | Section 3 | `Services/LocationService.cs` |
| Forms & Validation | Section 4 | `Views/Settings/SettingsPage.xaml` |
| Preferences API | Section 4 | `Services/PreferencesService.cs` |
| Theming | Section 4 | `Services/ThemeService.cs` |
| Platform-Specific Code | Section 5 | `Platforms/Android/Services/` |
| Audio Recording | Section 5 | `Platforms/*/AudioRecorderService.cs` |
| Charts | Section 6 | `Views/Dashboard/DashboardPage.xaml` |
| Custom Controls | Section 6 | `Controls/StatisticCard.xaml` |
| BindableProperty | Section 6 | `Controls/StatisticCard.xaml.cs` |

---

## 📚 React/React Native → MAUI Translation Table

| React Concept | MAUI Equivalent | Notes |
|---------------|-----------------|-------|
| `<View>` | `<VerticalStackLayout>` | Container |
| `<Text>` | `<Label>` | Display text |
| `<TextInput>` | `<Entry>` | Input field |
| `<FlatList>` | `<CollectionView>` | Scrolling list |
| `<Image>` | `<Image>` | Same! |
| `<TouchableOpacity>` | `<Button>` | Clickable |
| `useState()` | `INotifyPropertyChanged` | State management |
| `useEffect()` | `OnAppearing()` | Lifecycle |
| `props` | `BindableProperty` | Pass data to components |
| `Context API` | Dependency Injection | Share services |
| `navigation.navigate()` | `Shell.GoToAsync()` | Navigate |
| `AsyncStorage` | `Preferences API` | Simple storage |
| `SQLite` | `SQLite + EF Core` | Database |
| `fetch()` | `HttpClient` | API calls |
| `StyleSheet` | `XAML Styles` | Styling |
| `.map()` | `ItemTemplate` | List rendering |
| `&&` conditional | `IsVisible` binding | Conditional render |
| Event handler | `Command` binding | Button clicks |

---

## ✅ MASTERY CHECKLIST

### After completing all sections, you will know:

#### **XAML**
- [ ] All layout containers (Stack, Grid, Flex, Absolute)
- [ ] All basic controls (Label, Entry, Button, etc.)
- [ ] CollectionView with templates
- [ ] Data binding (one-way, two-way)
- [ ] Command binding
- [ ] Styles and themes
- [ ] Resource dictionaries
- [ ] Value converters
- [ ] Behaviors
- [ ] Triggers
- [ ] Gestures

#### **C#**
- [ ] Properties and fields
- [ ] Methods and constructors
- [ ] Async/await
- [ ] LINQ queries
- [ ] Interfaces
- [ ] Generics
- [ ] Events and delegates
- [ ] Extension methods
- [ ] Nullable types
- [ ] String formatting
- [ ] Collections (List, Dictionary, ObservableCollection)

#### **MAUI**
- [ ] Project structure
- [ ] MVVM pattern
- [ ] Shell navigation
- [ ] Data binding
- [ ] Dependency injection
- [ ] Platform-specific code
- [ ] Permissions
- [ ] File system
- [ ] Preferences
- [ ] SQLite database
- [ ] HTTP client
- [ ] Location services
- [ ] Camera/media
- [ ] Audio recording/playback
- [ ] Notifications
- [ ] Theming

#### **Architecture**
- [ ] MVVM pattern
- [ ] Repository pattern
- [ ] Dependency injection
- [ ] Service layer
- [ ] Separation of concerns
- [ ] Unit testing ViewModels

---

## 📞 How to Use This Document

1. **Before Starting a Section:** Read the concepts you'll learn
2. **While Building:** Refer to code examples and explanations
3. **After Completing:** Check off concepts in the mastery checklist
4. **For Future Projects:** Use as a quick reference for "how do I do X?"

---

**Last Updated:** October 30, 2025  
**Version:** 1.0  
**Purpose:** Comprehensive learning reference for MAUI development

