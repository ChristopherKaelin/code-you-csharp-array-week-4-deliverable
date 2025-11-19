Console.WriteLine("\n====================\n");

//	Place your code here
string? readResult;
bool validNumber = false;

int totalNumberOfWorkouts = 0;
int numberOfWorkouts = 0;

int totalLengthOfWorkouts = 0;
int completedLengthOfWorkouts = 0;

string? activityType = "";
int activityLength = 0;

while (!validNumber) {
    Console.Write("What is your goal number of total workouts for the month?  ");
    readResult = Console.ReadLine();
    validNumber = int.TryParse(readResult, out totalNumberOfWorkouts);
    if (!validNumber) {
        Console.WriteLine($"{readResult} is NOT a valid number.  Try Again");
    }
}

// Reset to false for the next user input
validNumber = false;
while (!validNumber) {
    Console.Write("What is your goal total length, in minutes?  ");
    readResult = Console.ReadLine();
    validNumber = int.TryParse(readResult, out totalLengthOfWorkouts);
    if (!validNumber) {
        Console.WriteLine($"{readResult} is NOT a valid number.  Try Again");
    }
}

// Reset to false for the next user input
validNumber = false;
while (!validNumber) {
    Console.Write("How many workouts have you already completed?  ");
    readResult = Console.ReadLine();
    validNumber = int.TryParse(readResult, out numberOfWorkouts);
    if (!validNumber) {
        Console.WriteLine($"{readResult} is NOT a valid number.  Try Again");
    }
}

string[] workoutTypes =  new string[numberOfWorkouts];
int[] workoutLengths =  new int[numberOfWorkouts];


Console.WriteLine($"Enter the type and time for your {numberOfWorkouts} completed workou(s).");

for (int i=0; i < numberOfWorkouts; i++)
{
    Console.Write($"Type for workout #{(i+1)}  => ");
    activityType = Console.ReadLine();
    validNumber = false;
    while (!validNumber) {
        Console.Write($"How many minutes was your {activityType} => ");
        readResult = Console.ReadLine();
        validNumber = int.TryParse(readResult, out activityLength);
    }
    if (activityType != null)
    {
        workoutTypes[i] = activityType;
    } else {
        workoutTypes[i] = "Unknown";
    }
    workoutLengths[i] = activityLength;
}

Console.WriteLine("\n\n\tWorkout\t\tLength(Min)");
Console.WriteLine("\t==========\t==========");
for (int i=0; i < numberOfWorkouts; i++)
{
    Console.Write($"\t{workoutTypes[i]}");
    for (int t=0; t < (15 - workoutTypes[i].Length)/5; t++)
    {
            Console.Write($"\t");
    }
    Console.WriteLine($"  {workoutLengths[i]}");
    completedLengthOfWorkouts += workoutLengths[i];
}

Console.WriteLine($"\t\t\t----------");
Console.WriteLine($"\t\t\t  {completedLengthOfWorkouts}");

int remainingWorkouts = totalNumberOfWorkouts - numberOfWorkouts;
int remainingMinutes = totalLengthOfWorkouts - completedLengthOfWorkouts;
Console.WriteLine($"\n\n{remainingWorkouts} remaining workouts and {remainingMinutes} remaining minutes");

var minutesPerWorkout = Math.Ceiling( (float)remainingMinutes / (float)remainingWorkouts);
Console.WriteLine($"If you do {minutesPerWorkout} minutes per workout, that will give you {minutesPerWorkout*remainingWorkouts} more minutes");


Console.WriteLine("\n\n\n====================\n");
