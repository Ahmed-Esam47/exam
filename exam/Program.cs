using System;

public class Answer : ICloneable
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }

    public Answer(int answerId, string answerText)
    {
        AnswerId = answerId;
        AnswerText = answerText;
    }

    public object Clone()
    {
        return new Answer(AnswerId, AnswerText);
    }

    public override string ToString()
    {
        return $"{AnswerId}. {AnswerText}";
    }
}

public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Mark { get; set; }
    public Answer[] AnswerList { get; set; }
    public int RightAnswerIndex { get; set; }

    public Question() : this("", "", 0) { }

    public Question(string header, string body, int mark)
    {
        Header = header;
        Body = body;
        Mark = mark;
    }
    public abstract void DisplayQuestion();

    public virtual object Clone()
    {
        Question cloned = (Question)this.MemberwiseClone();
        cloned.AnswerList = new Answer[AnswerList.Length];
        for (int i = 0; i < AnswerList.Length; i++)
        {
            cloned.AnswerList[i] = (Answer)AnswerList[i].Clone();
        }
        return cloned;
    }

    public int CompareTo(Question other)
    {
        if (other == null) return 1;
        return this.Mark.CompareTo(other.Mark);
    }

    public override string ToString()
    {
        return $"Question: {Header} - {Body} (Mark: {Mark})";
    }
}

public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion() : base()
    {
        AnswerList = new Answer[2];
        AnswerList[0] = new Answer(1, "True");
        AnswerList[1] = new Answer(2, "False");
    }

    public TrueFalseQuestion(string header, string body, int mark, int rightAnswerIndex)
        : base(header, body, mark)
    {
        AnswerList = new Answer[2];
        AnswerList[0] = new Answer(1, "True");
        AnswerList[1] = new Answer(2, "False");
        RightAnswerIndex = rightAnswerIndex;
    }

    public override void DisplayQuestion()
    {
        Console.WriteLine($"Header: {Header}");
        Console.WriteLine($"Question: {Body}");
        Console.WriteLine($"Mark: {Mark}");
        Console.WriteLine("Choose True or False:");
        foreach (var answer in AnswerList)
        {
            Console.WriteLine($"\t{answer}");
        }
    }

    public override string ToString()
    {
        return $"True/False Question: {Header} - {Body} (Mark: {Mark})";
    }
}

public class MCQQuestion : Question
{
    public MCQQuestion() : base() { }

    public MCQQuestion(string header, string body, int mark, Answer[] answers, int rightAnswerIndex)
        : base(header, body, mark)
    {
        AnswerList = answers;
        RightAnswerIndex = rightAnswerIndex;
    }

    public override void DisplayQuestion()
    {
        Console.WriteLine($"Header: {Header}");
        Console.WriteLine($"Question: {Body}");
        Console.WriteLine($"Mark: {Mark}");
        Console.WriteLine("Choose one answer:");
        foreach (var answer in AnswerList)
        {
            Console.WriteLine($"\t{answer}");
        }
    }

    public override string ToString()
    {
        return $"MCQ Question: {Header} - {Body} (Mark: {Mark})";
    }
}

public abstract class Exam : ICloneable
{
    public int TimeOfExam { get; set; }
    public int NumberOfQuestions { get; set; }
    public Question[] Questions { get; set; }

    public Exam() : this(0, 0) { }

    public Exam(int timeOfExam, int numberOfQuestions)
    {
        TimeOfExam = timeOfExam;
        NumberOfQuestions = numberOfQuestions;
        Questions = new Question[numberOfQuestions];
    }

    public abstract void ShowExam();

    public virtual object Clone()
    {
        Exam cloned = (Exam)this.MemberwiseClone();
        cloned.Questions = new Question[Questions.Length];
        for (int i = 0; i < Questions.Length; i++)
        {
            cloned.Questions[i] = (Question)Questions[i].Clone();
        }
        return cloned;
    }

    public override string ToString()
    {
        return $"Exam - Time: {TimeOfExam} minutes, Questions: {NumberOfQuestions}";
    }
}

public class FinalExam : Exam
{
    public FinalExam() : base() { }

    public FinalExam(int timeOfExam, int numberOfQuestions) : base(timeOfExam, numberOfQuestions) { }

    public override void ShowExam()
    {
        Console.WriteLine("=== FINAL EXAM ===");
        Console.WriteLine($"Time: {TimeOfExam} minutes");
        Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
        Console.WriteLine();

        int totalScore = 0;
        int userScore = 0;

        for (int i = 0; i < Questions.Length; i++)
        {
            Console.WriteLine($"Question {i + 1}:");
            Questions[i].DisplayQuestion();

            int userAnswer = GetValidAnswerInput(Questions[i].AnswerList.Length);
            totalScore += Questions[i].Mark;

            if (userAnswer - 1 == Questions[i].RightAnswerIndex)
            {
                userScore += Questions[i].Mark;
                Console.WriteLine("Correct!");
            }
            else
            {
                Console.WriteLine($"Wrong! Correct answer: {Questions[i].AnswerList[Questions[i].RightAnswerIndex].AnswerText}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("=== FINAL EXAM RESULTS ===");
        Console.WriteLine($"Your Score: {userScore}/{totalScore}");
        Console.WriteLine($"Grade: {(double)userScore / totalScore * 100:F1}%");
    }

    private int GetValidAnswerInput(int maxOptions)
    {
        int userAnswer;
        while (true)
        {
            Console.Write($"Your answer (1-{maxOptions}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out userAnswer) && userAnswer >= 1 && userAnswer <= maxOptions)
            {
                return userAnswer;
            }
            else
            {
                Console.WriteLine($"Invalid input! Please enter a number between 1 and {maxOptions}.");
            }
        }
    }

    public override string ToString()
    {
        return $"Final Exam - Time: {TimeOfExam} minutes, Questions: {NumberOfQuestions}";
    }
}

public class PracticalExam : Exam
{
    public PracticalExam() : base() { }

    public PracticalExam(int timeOfExam, int numberOfQuestions) : base(timeOfExam, numberOfQuestions) { }

    public override void ShowExam()
    {
        Console.WriteLine("=== PRACTICAL EXAM ===");
        Console.WriteLine($"Time: {TimeOfExam} minutes");
        Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
        Console.WriteLine();

        int[] userAnswers = new int[Questions.Length];

        for (int i = 0; i < Questions.Length; i++)
        {
            Console.WriteLine($"Question {i + 1}:");
            Questions[i].DisplayQuestion();

            int userAnswer = GetValidAnswerInput(Questions[i].AnswerList.Length);
            userAnswers[i] = userAnswer - 1;
            Console.WriteLine();
        }

        Console.WriteLine("=== PRACTICAL EXAM - RIGHT ANSWERS ===");
        for (int i = 0; i < Questions.Length; i++)
        {
            Console.WriteLine($"Question {i + 1}: {Questions[i].Body}");
            Console.WriteLine($"Right Answer: {Questions[i].AnswerList[Questions[i].RightAnswerIndex].AnswerText}");
            Console.WriteLine();
        }
    }

    private int GetValidAnswerInput(int maxOptions)
    {
        int userAnswer;
        while (true)
        {
            Console.Write($"Your answer (1-{maxOptions}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out userAnswer) && userAnswer >= 1 && userAnswer <= maxOptions)
            {
                return userAnswer;
            }
            else
            {
                Console.WriteLine($"Invalid input! Please enter a number between 1 and {maxOptions}.");
            }
        }
    }

    public override string ToString()
    {
        return $"Practical Exam - Time: {TimeOfExam} minutes, Questions: {NumberOfQuestions}";
    }
}

public class Subject : ICloneable
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam ExamOfSubject { get; set; }

    public Subject() : this(0, "") { }

    public Subject(int subjectId, string subjectName)
    {
        SubjectId = subjectId;
        SubjectName = subjectName;
    }

    public void CreateExam()
    {
        Console.WriteLine($"Creating exam for subject: {SubjectName}");
        Console.WriteLine("Choose exam type:");
        Console.WriteLine("1. Final Exam");
        Console.WriteLine("2. Practical Exam");

        int choice = GetValidMenuChoice(1, 2, "exam type");

        int time = GetValidIntegerInput("Enter exam time (minutes): ", 1, 300);
        int numQuestions = GetValidIntegerInput("Enter number of questions: ", 1, 50);

        if (choice == 1)
        {
            ExamOfSubject = new FinalExam(time, numQuestions);
            CreateFinalExamQuestions();
        }
        else
        {
            ExamOfSubject = new PracticalExam(time, numQuestions);
            CreatePracticalExamQuestions();
        }

        Console.WriteLine("Exam created successfully!");
    }

    private void CreateFinalExamQuestions()
    {
        for (int i = 0; i < ExamOfSubject.NumberOfQuestions; i++)
        {
            Console.WriteLine($"Creating Question {i + 1}:");
            Console.WriteLine("Choose question type:");
            Console.WriteLine("1. True/False");
            Console.WriteLine("2. MCQ");

            int qType = GetValidMenuChoice(1, 2, "question type");

            Console.Write("Enter question header: ");
            string header = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(header))
            {
                Console.WriteLine("Header cannot be empty! Using default header.");
                header = $"Question {i + 1} Header";
            }

            Console.Write("Enter question body: ");
            string body = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine("Question body cannot be empty! Using default body.");
                body = $"Question {i + 1} Body";
            }

            int mark = GetValidIntegerInput("Enter question mark: ", 1, 100);

            if (qType == 1)
            {
                int rightAnswer = GetValidMenuChoice(1, 2, "correct answer (1 for True, 2 for False)");
                ExamOfSubject.Questions[i] = new TrueFalseQuestion(header, body, mark, rightAnswer - 1);
            }
            else
            {
                int numChoices = GetValidIntegerInput("Enter number of choices: ", 2, 10);

                Answer[] answers = new Answer[numChoices];
                for (int j = 0; j < numChoices; j++)
                {
                    Console.Write($"Enter choice {j + 1}: ");
                    string choiceText = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(choiceText))
                    {
                        Console.WriteLine($"Choice cannot be empty! Using default choice.");
                        choiceText = $"Choice {j + 1}";
                    }
                    answers[j] = new Answer(j + 1, choiceText);
                }

                int rightAnswer = GetValidMenuChoice(1, numChoices, "correct answer number");
                ExamOfSubject.Questions[i] = new MCQQuestion(header, body, mark, answers, rightAnswer - 1);
            }
        }
    }

    private void CreatePracticalExamQuestions()
    {
        Console.WriteLine("Creating MCQ questions for Practical Exam:");
        for (int i = 0; i < ExamOfSubject.NumberOfQuestions; i++)
        {
            Console.WriteLine($"Creating MCQ Question {i + 1}:");

            Console.Write("Enter question header: ");
            string header = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(header))
            {
                Console.WriteLine("Header cannot be empty! Using default header.");
                header = $"Question {i + 1} Header";
            }

            Console.Write("Enter question body: ");
            string body = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine("Question body cannot be empty! Using default body.");
                body = $"Question {i + 1} Body";
            }

            int mark = GetValidIntegerInput("Enter question mark: ", 1, 100);
            int numChoices = GetValidIntegerInput("Enter number of choices: ", 2, 10);

            Answer[] answers = new Answer[numChoices];
            for (int j = 0; j < numChoices; j++)
            {
                Console.Write($"Enter choice {j + 1}: ");
                string choiceText = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(choiceText))
                {
                    Console.WriteLine($"Choice cannot be empty! Using default choice.");
                    choiceText = $"Choice {j + 1}";
                }
                answers[j] = new Answer(j + 1, choiceText);
            }

            int rightAnswer = GetValidMenuChoice(1, numChoices, "correct answer number");
            ExamOfSubject.Questions[i] = new MCQQuestion(header, body, mark, answers, rightAnswer - 1);
        }
    }

    private int GetValidMenuChoice(int min, int max, string choiceType)
    {
        int choice;
        while (true)
        {
            Console.Write($"Enter your choice ({min}-{max}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out choice) && choice >= min && choice <= max)
            {
                return choice;
            }
            else
            {
                Console.WriteLine($"Invalid {choiceType}! Please enter a number between {min} and {max}.");
            }
        }
    }

    private int GetValidIntegerInput(string prompt, int min, int max)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }
            else
            {
                Console.WriteLine($"Invalid input! Please enter a number between {min} and {max}.");
            }
        }
    }

    public object Clone()
    {
        Subject cloned = (Subject)this.MemberwiseClone();
        if (ExamOfSubject != null)
        {
            cloned.ExamOfSubject = (Exam)ExamOfSubject.Clone();
        }
        return cloned;
    }

    public override string ToString()
    {
        return $"Subject: {SubjectName} (ID: {SubjectId})";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== EXAMINATION SYSTEM ===");

        int subjectId = GetValidIntegerInput("Enter Subject ID: ", 1, 9999);

        Console.Write("Enter Subject Name: ");
        string subjectName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(subjectName))
        {
            Console.WriteLine("Subject name cannot be empty! Using default name.");
            subjectName = "Subject";
        }

        Subject subject = new Subject(subjectId, subjectName);

        Console.WriteLine($"\nSubject created: {subject}");

        subject.CreateExam();

        Console.WriteLine("\nReady to take the exam? Press any key to start...");
        Console.ReadKey();
        Console.Clear();

        subject.ExamOfSubject.ShowExam();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static int GetValidIntegerInput(string prompt, int min, int max)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }
            else
            {
                Console.WriteLine($"Invalid input! Please enter a number between {min} and {max}.");
            }
        }
    }
}

