using Microsoft.EntityFrameworkCore;
using SmartFit.API.Models;

namespace SmartFit.API.Data;

public static class ExerciseSeeder
{
    public static async Task SeedAsync(SmartFitDbContext context)
    {
        if (await context.Exercises.AnyAsync())
        {
            return;
        }

        var exercises = new List<Exercise>();
        var videos = new List<ExerciseVideo>();

        void AddExercise(
            string name,
            string muscleGroup,
            string equipment,
            string workoutLocation,
            string description,
            string youtubeVideoId,
            int? durationSeconds,
            int startSeconds = 0)
        {
            var exercise = new Exercise
            {
                Name = name,
                MuscleGroup = muscleGroup,
                Equipment = equipment,
                WorkoutLocation = workoutLocation,
                Description = description,
                IsActive = true
            };

            exercises.Add(exercise);

            videos.Add(new ExerciseVideo
            {
                Exercise = exercise,
                Title = name,
                YouTubeVideoId = youtubeVideoId,
                DurationSeconds = durationSeconds,
                StartSeconds = startSeconds
            });
        }

      // CHEST
AddExercise("Barbell Bench Press", "Chest", "Barbell", "Gym", "Compound chest pressing exercise.", "CayG6UYqL8g", 25);

AddExercise("Bench Press", "Chest", "Barbell", "Gym", "Horizontal chest pressing exercise.", "CayG6UYqL8g", 25);

AddExercise("Incline Dumbbell Press", "Chest", "Dumbbells", "Gym", "Targets the upper chest.", "_NrQUYg7Nlc", 15);

AddExercise("Machine Chest Press", "Chest", "Machine", "Gym", "Machine-assisted chest pressing exercise.", "lRo9zZ7EwpM", 24);

AddExercise("Resistance Band Chest Press", "Chest", "Resistance Band", "Home", "Chest press using resistance bands.", "po8JwkjexbU", 52);

AddExercise("Incline Push-Ups", "Chest", "Bodyweight", "Home", "Push-ups performed on an elevated surface.", "0JUrOH--Kdk", 16);

AddExercise("Wall Push-Ups", "Chest", "Bodyweight", "Home", "Standing push-ups performed against a wall.", "G_c3QztMZNQ", 44);

// BACK
AddExercise("Assisted Pull-Ups", "Back", "Machine", "Gym", "Assisted vertical pulling exercise.", "oBGH9Uq43cY", 20);

AddExercise("Pull-Ups", "Back", "Pull-Up Bar", "Gym", "Bodyweight vertical pulling exercise.", "9yVGh3XbJ34", 20);

AddExercise("Barbell Rows", "Back", "Barbell", "Gym", "Compound rowing exercise.", "9Gf-Ourup_k", 11);

AddExercise("Chest-Supported Dumbbell Rows", "Back", "Dumbbells", "Gym", "Dumbbell rows performed with chest support.", "0-DXJiceG-0", 14);

AddExercise("Chest-Supported Machine Rows", "Back", "Machine", "Gym", "Machine rows performed with chest support.", "kBiaTHyKH0Y", 21);

AddExercise("Chest-Supported Rows", "Back", "Dumbbells", "Gym", "Supported rowing exercise.", "0-DXJiceG-0", 14);

AddExercise("Lat Pulldowns", "Back", "Cable Machine", "Gym", "Vertical pulling exercise targeting the lats.", "RTNmVfnRitA", 207);

AddExercise("Neutral-Grip Lat Pulldowns", "Back", "Cable Machine", "Gym", "Lat pulldowns using a neutral grip.", "Mnncq0ePDWU", 40);

AddExercise("Resistance Band Rows", "Back", "Resistance Band", "Home", "Rowing exercise using resistance bands.", "j7ABJGauUEk", 12);

AddExercise("Seated Cable Rows", "Back", "Cable Machine", "Gym", "Seated horizontal pulling exercise.", "8j9uGQiNQB4", 24);

AddExercise("Straight-Arm Cable Pulldowns", "Back", "Cable Machine", "Gym", "Straight-arm exercise targeting the lats.", "CLlpzP02cgs", 39);

// SHOULDERS
AddExercise("Dumbbell Lateral Raises", "Shoulders", "Dumbbells", "Gym", "Targets the lateral deltoids.", "XPPfnSEATJA", 18);

AddExercise("Lateral Raises", "Shoulders", "Dumbbells", "Gym", "Shoulder isolation exercise.", "XPPfnSEATJA", 18);

AddExercise("Face Pulls", "Shoulders", "Cable Machine", "Gym", "Targets the rear deltoids and upper back.", "eTCBSFlCJ_s", 26);

AddExercise("Resistance Band Shoulder Press", "Shoulders", "Resistance Band", "Home", "Overhead press using resistance bands.", "Q7EMG4O5MLw", 41);

AddExercise("Seated Dumbbell Shoulder Press", "Shoulders", "Dumbbells", "Gym", "Seated overhead pressing exercise.", "SSXS4Z8OkCg", 17);

AddExercise("Shoulder Press", "Shoulders", "Dumbbells", "Gym", "Overhead shoulder pressing exercise.", "SSXS4Z8OkCg", 17);

// BICEPS
AddExercise("Cable Biceps Curls", "Biceps", "Cable Machine", "Gym", "Biceps curls using a cable machine.", "J6KJt6Kv7Ao", 44);

AddExercise("Dumbbell Biceps Curls", "Biceps", "Dumbbells", "Both", "Traditional dumbbell biceps curls.", "iui51E31sX8", 14);

AddExercise("EZ-Bar Biceps Curls", "Biceps", "EZ-Bar", "Gym", "Biceps curls using an EZ-bar.", "PpLPrakn0eQ", 48);

AddExercise("Hammer Curls", "Biceps", "Dumbbells", "Both", "Neutral-grip dumbbell curls.", "nN387jHVUN8", 21);

AddExercise("Incline Dumbbell Curls", "Biceps", "Dumbbells", "Gym", "Biceps curls performed on an incline bench.", "aG7CXiKxepw", 15);

AddExercise("Resistance Band Biceps Curls", "Biceps", "Resistance Band", "Home", "Biceps curls using resistance bands.", "sgP2i6_y4uk", 50);

// TRICEPS
AddExercise("Cable Triceps Pushdowns", "Triceps", "Cable Machine", "Gym", "Triceps pushdowns using a cable machine.", "FiaoxKgRgNA", 14);

AddExercise("Dumbbell Triceps Kickbacks", "Triceps", "Dumbbells", "Both", "Triceps isolation exercise using dumbbells.", "TsNoEJGyUw0", 49);

AddExercise("Overhead Triceps Extensions", "Triceps", "Dumbbells", "Both", "Overhead extension targeting the triceps.", "HADoxgsslvw", 11);

AddExercise("Resistance Band Triceps Extensions", "Triceps", "Resistance Band", "Home", "Triceps extensions using resistance bands.", "xD2SKoJ-naU", 23);

AddExercise("Rope Triceps Pushdowns", "Triceps", "Cable Machine", "Gym", "Triceps pushdowns using a rope attachment.", "VJMvrtzG_go", 19);

AddExercise("Triceps Pushdowns", "Triceps", "Cable Machine", "Gym", "Cable exercise targeting the triceps.", "FiaoxKgRgNA", 14);

// LEGS AND GLUTES
AddExercise("Barbell Hip Thrusts", "Legs and Glutes", "Barbell", "Gym", "Hip extension exercise targeting the glutes.", "W86oVlnLqY4", 37);

AddExercise("Barbell Squats", "Legs and Glutes", "Barbell", "Gym", "Compound lower-body strength exercise.", "-bJIpOq-LWk", 12);

AddExercise("Bodyweight Good Mornings", "Legs and Glutes", "Bodyweight", "Both", "Hip hinge exercise targeting the posterior chain.", "uwSX-aX6YAM", 13);

AddExercise("Bodyweight Squats", "Legs and Glutes", "Bodyweight", "Both", "Squats performed without additional weight.", "LLyhvvdcLB8", 52);

AddExercise("Bulgarian Split Squats", "Legs and Glutes", "Bench", "Both", "Single-leg squat with rear foot elevated.", "hbw7hdyOpq0", 21);

AddExercise("Calf Raises", "Legs and Glutes", "Bodyweight", "Both", "Exercise targeting the calf muscles.", "CtpPV2FBkG4", 116);

AddExercise("Dumbbell Romanian Deadlifts", "Legs and Glutes", "Dumbbells", "Both", "Hip hinge targeting the hamstrings and glutes.", "aa57T45iFSE", 30);

AddExercise("Dumbbell Walking Lunges", "Legs and Glutes", "Dumbbells", "Both", "Walking lunges using dumbbells.", "Gy6NzwJyN-E", 19);

AddExercise("Glute Bridges", "Legs and Glutes", "Bodyweight", "Both", "Floor-based hip extension exercise.", "tqp5XQPpTxY", 21);

AddExercise("Goblet Squats", "Legs and Glutes", "Dumbbells", "Both", "Squats holding a weight in front of the chest.", "nfX7IFK9UNI", 29);

AddExercise("Hack Squats", "Legs and Glutes", "Machine", "Gym", "Machine-assisted squat targeting the quadriceps.", "0tn5K9NlCfo", 83);

AddExercise("Hip Thrusts", "Legs and Glutes", "Bodyweight", "Both", "Hip extension targeting the glute muscles.", "lS-RtqkLeeE", 31);

AddExercise("Leg Curls", "Legs and Glutes", "Machine", "Gym", "Isolation exercise targeting the hamstrings.", "lUH80pneL5w", 21);

AddExercise("Leg Extensions", "Legs and Glutes", "Machine", "Gym", "Isolation exercise targeting the quadriceps.", "AkwOuMGg5xw", 31);

AddExercise("Leg Press", "Legs and Glutes", "Machine", "Gym", "Compound lower-body pressing exercise.", "cDGOn-yfKJA", 33);

AddExercise("Lying Leg Curls", "Legs and Glutes", "Machine", "Gym", "Hamstring curls performed in a lying position.", "lUH80pneL5w", 21);

AddExercise("Reverse Lunges", "Legs and Glutes", "Bodyweight", "Both", "Backward lunges targeting the legs and glutes.", "3QoJr2fAtuE", 72);

AddExercise("Romanian Deadlifts", "Legs and Glutes", "Barbell", "Gym", "Hip hinge targeting the hamstrings and glutes.", "bT5OOBgY4bc", 17);

AddExercise("Seated Calf Raises", "Legs and Glutes", "Machine", "Gym", "Seated exercise targeting the calf muscles.", "W-NU8NUS8lI", 126);

AddExercise("Seated Leg Curls", "Legs and Glutes", "Machine", "Gym", "Seated hamstring isolation exercise.", "_2Kd0d-JEUM", 25);

AddExercise("Squats", "Legs and Glutes", "Bodyweight", "Both", "Fundamental lower-body exercise.", "LLyhvvdcLB8", 52);

AddExercise("Standing Calf Raises", "Legs and Glutes", "Bodyweight", "Both", "Standing exercise targeting the calves.", "CtpPV2FBkG4", 116);

AddExercise("Step-Ups", "Legs and Glutes", "Bench", "Both", "Single-leg stepping exercise using an elevated platform.", "URHdW9js6DM", 63);

// ABS AND CORE
AddExercise("Bird Dogs", "Abs and Core", "Bodyweight", "Both", "Core stability exercise using opposite arm and leg extensions.", "ZdAHe9_HeEw", 25);

AddExercise("Dead Bugs", "Abs and Core", "Bodyweight", "Both", "Core stability exercise performed on the back.", "bxn9FBrt4-A", 30);

AddExercise("Plank", "Abs and Core", "Bodyweight", "Both", "Isometric exercise targeting core stability.", "mwlp75MS6Rg", 14);

AddExercise("Standing Knee Raises", "Abs and Core", "Bodyweight", "Both", "Standing exercise targeting the core and hip flexors.", "OQTnTwW-8ec", 30);

// CARDIO
AddExercise("Brisk Walking", "Cardio", "None", "Both", "Moderate-intensity walking exercise.", "ludLE7q8Zas", 47);

AddExercise("Brisk Walking or Marching in Place", "Cardio", "None", "Both", "Low-impact cardiovascular exercise.", "ludLE7q8Zas", 47);

AddExercise("Brisk Walking or Stationary Bike", "Cardio", "Optional Stationary Bike", "Both", "Cardiovascular exercise with walking or cycling options.", "ludLE7q8Zas", 47);

AddExercise("Easy Walking", "Cardio", "None", "Both", "Low-intensity walking for recovery or warm-up.", "P9MiooDjeUk", null, 44);

AddExercise("Fast Marching Intervals", "Cardio", "None", "Both", "Interval training using fast marching movements.", "ilNTIpmqoGk", 25);

AddExercise("Marching in Place", "Cardio", "None", "Both", "Low-impact cardio performed in one location.", "_Ox0N-Ab3Sc", 119);

AddExercise("Stationary Bicycle", "Cardio", "Stationary Bike", "Both", "Low-impact cardiovascular cycling exercise.", "_XwaTigA2_Y", 41);

AddExercise("Stationary Bike or Brisk Walking", "Cardio", "Optional Stationary Bike", "Both", "Cardiovascular exercise using cycling or walking.", "_XwaTigA2_Y", 41);

AddExercise("Treadmill Brisk Walking", "Cardio", "Treadmill", "Both", "Moderate-intensity treadmill walking.", "tBNqEwcvYjU", null, 456);

AddExercise("Treadmill Easy Walking", "Cardio", "Treadmill", "Both", "Low-intensity treadmill walking.", "tBNqEwcvYjU", null, 47);

// STRETCHING, MOBILITY AND RECOVERY
AddExercise("Cat-Cow Stretch", "Stretching and Recovery", "Bodyweight", "Both", "Gentle spinal mobility exercise.", "CE_5RWjFA3Q", 52);

AddExercise("Deep Breathing and Relaxation", "Stretching and Recovery", "None", "Both", "Controlled breathing for relaxation and recovery.", "xH1JGQDCH7M", 70);

AddExercise("Dynamic Warm-Up", "Stretching and Recovery", "Bodyweight", "Both", "Dynamic movements to prepare the body for exercise.", "divaflydT7M", 357);

AddExercise("Gentle Full Body Stretching", "Stretching and Recovery", "Bodyweight", "Both", "Gentle stretching routine for the entire body.", "zyEkY6o-ofg", 304);

AddExercise("Gentle Hamstring Stretch", "Stretching and Recovery", "Bodyweight", "Both", "Gentle stretch targeting the hamstrings.", "h_yZV27H684", 28);

AddExercise("Gentle Stretching", "Stretching and Recovery", "Bodyweight", "Both", "Low-intensity stretching for flexibility and recovery.", "zyEkY6o-ofg", 304);

AddExercise("Hip Flexor Stretch", "Stretching and Recovery", "Bodyweight", "Both", "Kneeling stretch targeting the hip flexors.", "UU7Nqd_Dric", 36);

AddExercise("Standing Hip Flexor Stretch", "Stretching and Recovery", "Bodyweight", "Both", "Standing stretch targeting the hip flexors.", "WEb0pHYhfBY", 25);

AddExercise("Standing Quadriceps Stretch", "Stretching and Recovery", "Bodyweight", "Both", "Standing stretch targeting the quadriceps.", "XBLIiQS5RQI", 27);

// ADDITIONAL CARDIO VIDEO DEMONSTRATIONS

videos.Add(new ExerciseVideo
{
    Exercise = exercises.Single(e =>
        e.Name == "Brisk Walking or Marching in Place"),
    Title = "Marching in Place",
    YouTubeVideoId = "_Ox0N-Ab3Sc",
    DurationSeconds = 119,
    StartSeconds = 0
});

videos.Add(new ExerciseVideo
{
    Exercise = exercises.Single(e =>
        e.Name == "Brisk Walking or Stationary Bike"),
    Title = "Stationary Bicycle",
    YouTubeVideoId = "_XwaTigA2_Y",
    DurationSeconds = 41,
    StartSeconds = 0
});

videos.Add(new ExerciseVideo
{
    Exercise = exercises.Single(e =>
        e.Name == "Stationary Bike or Brisk Walking"),
    Title = "Brisk Walking",
    YouTubeVideoId = "ludLE7q8Zas",
    DurationSeconds = 47,
    StartSeconds = 0
});

        await context.Exercises.AddRangeAsync(exercises);
        await context.ExerciseVideos.AddRangeAsync(videos);

        await context.SaveChangesAsync();
    }
}