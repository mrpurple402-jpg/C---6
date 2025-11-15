string[] questionsOne = {
 "Which cat family is the largest?",
 "What color is called 'turquoise'?",
 "What kind of women in Turkmenistan wear yellow headscarves?",
 "What does algology study?",
 "The minimum normal body temperature of a dog is",
 "Which country gave the Statue of Liberty to America?",
 "How many zeros are there in the number googol?",
 "What dog breed is named after the person who bred it?",
 "What metal gave its name to fillings?"
};

string[] questionsTwo = {
    "Which country's astronaut was the first to set foot on the Moon?",
    "Which continent is home to the highest mountain on Earth?",
    "How many stars are there on the US flag?",
    "In what year did Christopher Columbus discover America?",
    "Which scientist discovered the law of universal gravitation after an apple fell on his head?",
    "In which country did paper first appear?",
    "Which unit of measurement for information is considered the smallest?",
    "Which ruler became the first Emperor of All Russia?",
    "What metal gave its name to fillings?"
};
string[] firstPlayerAnswers = new string[questionsOne.Length];
string[] SecondPlayerAnswers = new string[questionsTwo.Length];
Console.WriteLine("Вопросы для первого игрока");
for (int i = 0; i < questionsOne.Length; i++)
{
    Console.WriteLine(questionsOne[i]);
    firstPlayerAnswers[i] = Console.ReadLine();
}
File.WriteAllLines("responsesPlayerOne.txt", firstPlayerAnswers);
string[] correctAnswersPlayerOne = File.ReadAllLines("answersplayerOne.txt");
Console.WriteLine("Вопросы для второго игрока");
for (int i = 0; i < questionsTwo.Length; i++)
{
    Console.WriteLine(questionsTwo[i]);
    SecondPlayerAnswers[i] = Console.ReadLine();
}
File.WriteAllLines("responsesPlayerTwo.txt",SecondPlayerAnswers);
string[] correctAnswersPlayerTwo = File.ReadAllLines("answersplayerTwo.txt");
int CheckAnswers(string[] playerAnswers, string[] correctAnswers)
{
    int scores = 0;
    for (int i = 0; i < playerAnswers.Length; i++)
    {
        if (playerAnswers[i] == correctAnswers[i])
        {
            scores += 10;
        }
    }
    return scores;
}
int firstPlayerScores = CheckAnswers(firstPlayerAnswers,correctAnswersPlayerOne);
Console.WriteLine($"Игрок 1 набрал {firstPlayerScores} очков.");
int SecondPlayerScores = CheckAnswers(SecondPlayerAnswers,correctAnswersPlayerTwo);
Console.WriteLine($"Игрок 2 набрал {SecondPlayerScores} очков.");

if (firstPlayerScores > SecondPlayerScores)
{
    Console.WriteLine("Первый игрок победил!");
}
else if (firstPlayerScores < SecondPlayerScores)
{
    Console.WriteLine("Второй игрок победил!");
}
else
{
    Console.WriteLine("Ничья!");
}