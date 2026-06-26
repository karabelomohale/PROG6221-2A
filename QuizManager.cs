using System.Collections.Generic;

namespace MemoryRecall
{
    public class QuizManager
    {
        public List<QuizQuestion> Questions
            = new List<QuizQuestion>();

        public int CurrentQuestion = 0;

        public int Score = 0;

        public QuizManager()
        {
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            Questions.Add(new QuizQuestion
            {
                Question = "What is phishing?",
                OptionA = "A scam email",
                OptionB = "A password",
                OptionC = "An antivirus",
                OptionD = "A browser",
                CorrectAnswer = "A"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What makes a strong password?",
                OptionA = "123456",
                OptionB = "Password",
                OptionC = "Letters, numbers and symbols",
                OptionD = "Your name",
                CorrectAnswer = "C"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What does malware do?",
                OptionA = "Protects devices",
                OptionB = "Damages systems",
                OptionC = "Improves speed",
                OptionD = "Creates backups",
                CorrectAnswer = "B"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What is ransomware?",
                OptionA = "Encrypts files",
                OptionB = "Firewall",
                OptionC = "Password manager",
                OptionD = "Browser",
                CorrectAnswer = "A"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What is 2FA?",
                OptionA = "Two-Factor Authentication",
                OptionB = "Two File Access",
                OptionC = "Double Firewall Access",
                OptionD = "Second File Account",
                CorrectAnswer = "A"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What should you do with suspicious links?",
                OptionA = "Open them",
                OptionB = "Ignore or verify them",
                OptionC = "Share them",
                OptionD = "Download them",
                CorrectAnswer = "B"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What is spyware?",
                OptionA = "Protective software",
                OptionB = "Monitoring software",
                OptionC = "Backup software",
                OptionD = "Gaming software",
                CorrectAnswer = "B"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "Why update software?",
                OptionA = "Security patches",
                OptionB = "Delete files",
                OptionC = "Slow PC",
                OptionD = "Remove internet",
                CorrectAnswer = "A"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "Which website is safer?",
                OptionA = "http://",
                OptionB = "https://",
                OptionC = "ftp://",
                OptionD = "file://",
                CorrectAnswer = "B"
            });

            Questions.Add(new QuizQuestion
            {
                Question = "What is social engineering?",
                OptionA = "Programming",
                OptionB = "Tricking people",
                OptionC = "Networking",
                OptionD = "Encryption",
                CorrectAnswer = "B"
            });
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (CurrentQuestion < Questions.Count)
            {
                return Questions[CurrentQuestion];
            }

            return null;
        }

        public bool CheckAnswer(string answer)
        {
            QuizQuestion question =
                GetCurrentQuestion();

            if (question == null)
            {
                return false;
            }

            bool correct =
                answer ==
                question.CorrectAnswer;

            if (correct)
            {
                Score++;
            }

            CurrentQuestion++;

            return correct;
        }

        public bool QuizFinished()
        {
            return CurrentQuestion >=
                   Questions.Count;
        }
    }
}