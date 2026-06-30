using System;
namespace TemplateMethodDesignPattern6;

/// <summary>
/// Consider a fitness application that provides workout routines. 
/// While all workouts have a similar structure, such as “Warm-up”, “Main Exercise”, and “Cool Down”, the specific exercises in each phase differ based on the type of workout.
/// </summary>

//Abstract Class(Template)
public abstract class WorkoutRoutine
{
    // The template method
    public void PerformWorkout()
    {
        WarmUp();
        MainExercise();
        CoolDown();
    }

    protected virtual void WarmUp()
    {
        Console.WriteLine("General stretching and light jogging.");
    }
    protected abstract void MainExercise();
    protected virtual void CoolDown()
    {
        Console.WriteLine("General stretching and deep breathing.");
    }
}

//Concrete Implementations:
//For Cardio Routine
public class CardioRoutine : WorkoutRoutine
{
    protected override void MainExercise()
    {
        Console.WriteLine("Performing 30 minutes of high-intensity interval training.");
    }
}

//For Strength Training
public class StrengthTrainingRoutine : WorkoutRoutine
{
    protected override void MainExercise()
    {
        Console.WriteLine("Performing 4 sets of weight lifting exercises targeting different muscle groups.");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Cardio Workout:");
        WorkoutRoutine cardio = new CardioRoutine();
        cardio.PerformWorkout();

        Console.WriteLine("\nStrength Training Workout:");
        WorkoutRoutine strengthTraining = new StrengthTrainingRoutine();
        strengthTraining.PerformWorkout();

        Console.ReadKey();
    }
}