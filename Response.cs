using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MemoryRecall
{
    internal class Response
    {
        Random random = new Random();

        public string currentTopic = "";
        public string memoryFile = "";

        public void SetUserMemory(string userName)
        {
            memoryFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{userName}_memory.txt");
        }

        // Expanded with a friendly, conversational tone and the {name} placeholder!
        Dictionary<string, string[]> cyberResponses = new Dictionary<string, string[]>()
        {
            {
                "greeting",
                new string[]
                {
                    "Hello {name}! I'm Talkly. What cybersecurity topic can I help you explore today?",
                    "Hey there, {name}! Ready to talk about online safety?",
                    "Hi {name}! I am your personal cybersecurity assistant. Ask me about malware, passwords, or phishing!"
                }
            },
            {
                "phishing",
                new string[]
                {
                    "Great question, {name}. Phishing is essentially a digital disguise. Scammers use fake emails or websites to trick you into handing over your personal info.",
                    "Think of phishing as a digital con artist. They pretend to be a trusted company (like your bank) to steal your data.",
                    "Whenever you see an email creating a massive sense of urgency, be careful! That's a classic phishing tactic to make you panic and click.",
                    "Phishing attacks rely on tricking human beings rather than hacking computers. Never click a suspicious link, {name}!"
                }
            },
            {
                "malware",
                new string[]
                {
                    "Ah, malware. It stands for 'malicious software' and it is basically a catch-all term for any code designed to harm or exploit your devices.",
                    "There are many types of malware, {name}. For example, ransomware locks your files until you pay, while spyware secretly watches what you do.",
                    "Nobody likes a computer virus! Viruses are a specific type of malware that attach themselves to clean files and spread throughout your system.",
                    "To keep it simple, {name}, malware is the bad stuff. Keeping your antivirus updated is the best way to keep it off your computer.",
                    "Have you heard of a Trojan? It's a type of malware that disguises itself as legitimate software, tricking you into installing it."
                }
            },
            {
                "passwords",
                new string[]
                {
                    "Passwords are the keys to your digital life, {name}. A strong one should have a mix of letters, numbers, and symbols.",
                    "Here is a golden rule: never reuse the same password across multiple websites. If one site gets hacked, all your accounts are at risk!",
                    "I highly recommend using a Password Manager. It remembers all your complex passwords so you only have to remember one master key.",
                    "Passwords are great, but Two-Factor Authentication (2FA) is even better. It adds a second layer of security, like a text message code, just to be safe."
                }
            }
        };

        Dictionary<string, string[]> cyberTips = new Dictionary<string, string[]>()
        {
            {
                "phishing",
                new string[]
                {
                    "Here is a quick tip, {name}: Always double-check the actual sender's email address, not just the display name!",
                    "Pro Tip: If an email asks you to click a link to log in, ignore it. Open your browser and type the website address in yourself.",
                    "Tip: Hover your mouse over a link without clicking it. It will show you the true destination url!"
                }
            },
            {
                "malware",
                new string[]
                {
                    "Security Tip: Keep your operating system and apps updated. Those updates patch the holes that malware tries to sneak through.",
                    "Here is a tip, {name}: Never plug in a random USB drive you found lying around. That is a classic way to spread malware.",
                    "Tip: Stick to downloading software from official stores or verified developer websites."
                }
            },
            {
                "passwords",
                new string[]
                {
                    "Tip: Try using a 'Passphrase' instead of a password. A sentence like 'BlueMonkeyEats4Apples!' is easy to remember and incredibly hard to crack.",
                    "Security Tip: Turn on Two-Factor Authentication (2FA) for your email and banking right now. It is a lifesaver!",
                    "Tip: Don't use personal info like pet names or birthdays in your password, {name}. Hackers can easily find that on your social media."
                }
            }
        };

        Dictionary<string, string[]> topicKeywords = new Dictionary<string, string[]>()
        {
            {
                "greeting",
                new string[] { "hello", "hi", "hey", "sup", "morning", "afternoon", "who are you", "what are you" }
            },
            {
                "phishing",
                new string[] { "phishing", "fake email", "suspicious email", "scam", "scammed" }
            },
            {
                "malware",
                new string[] { "virus", "trojan", "spyware", "adware", "malware", "ransomware", "worm", "rootkit", "infected", "antivirus", "hack" }
            },
            {
                "passwords",
                new string[] { "password", "passwords", "login", "authentication", "2fa", "security key" }
            }
        };

        public string ChatBotResponse(string message, string userName)
        {
            message = message.ToLower();

            if (message == "exit")
            {
                System.Windows.Application.Current.Shutdown();
            }

            if (message.Contains("favorite topic") || message.Contains("favourite topic") ||
                message.Contains("most asked") || message.Contains("history"))
            {
                string favorite = ReadFavoriteTopic();
                if (!string.IsNullOrEmpty(favorite))
                {
                    return $"I was looking at your history, {userName}, and your favorite topic seems to be '{favorite}'. You sure are curious about it!";
                }
                return "We haven't chatted enough for me to know your favorite topic yet. Ask me a few more questions first!";
            }

            if (message.Contains("tip") || message.Contains("tips"))
            {
                if (!string.IsNullOrEmpty(currentTopic) && cyberTips.ContainsKey(currentTopic))
                {
                    string[] tips = cyberTips[currentTopic];
                    string selectedTip = tips[random.Next(tips.Length)];
                    return selectedTip.Replace("{name}", userName);
                }
                return "I have lots of tips! Just ask me about phishing, malware, or passwords first, and I’ll give you one specific to that topic.";
            }

            string sentiment = DetectSentiment(message);
            bool moreInfo = IsFollowUp(message);
            string topic = DetectTopic(message);

            if (string.IsNullOrEmpty(topic) && moreInfo && !string.IsNullOrEmpty(currentTopic))
            {
                topic = currentTopic;
            }

            if (!string.IsNullOrEmpty(topic))
            {
                // Prevent saving greetings to the analytics file
                if (topic != "greeting")
                {
                    currentTopic = topic;
                    SaveTopic(topic);
                }
                return BuildResponse(topic, sentiment, userName);
            }

            if (!string.IsNullOrEmpty(sentiment))
            {
                return GetSentimentSupport(sentiment, userName) + " What specific cybersecurity topic can I explain for you?";
            }

            return $"I'm not quite sure I caught that, {userName}. I'm still learning! Could you ask me about passwords, malware, or phishing?";
        }

        private string DetectTopic(string message)
        {
            foreach (var topic in topicKeywords)
            {
                if (topic.Value.Any(word => message.Contains(word)))
                {
                    return topic.Key;
                }
            }
            return "";
        }

        private string BuildResponse(string topic, string sentiment, string userName)
        {
            string[] responses = cyberResponses[topic];
            string response = responses[random.Next(responses.Length)];

            // This magically replaces {name} with the user's actual name!
            response = response.Replace("{name}", userName);

            string support = GetSentimentSupport(sentiment, userName);

            if (!string.IsNullOrEmpty(support))
            {
                return support + "\n\n" + response;
            }
            return response;
        }

        private string DetectSentiment(string message)
        {
            if (message.Contains("worried") || message.Contains("afraid") || message.Contains("nervous") || message.Contains("scared"))
                return "worried";

            if (message.Contains("angry") || message.Contains("frustrated") || message.Contains("confused") || message.Contains("lost"))
                return "frustrated";

            return "";
        }

        private string GetSentimentSupport(string sentiment, string userName)
        {
            if (sentiment == "worried")
                return $"Take a deep breath, {userName}. Cybersecurity can feel scary, but understanding it is the best way to stay safe. I am here to help.";

            if (sentiment == "frustrated")
                return $"I hear you, {userName}. Technology can be super frustrating sometimes. Let's break this down together.";

            return "";
        }

        private bool IsFollowUp(string message)
        {
            return message.Contains("explain more") || message.Contains("more details") || message.Contains("tell me more");
        }

        private void SaveTopic(string topic)
        {
            if (string.IsNullOrEmpty(memoryFile)) return;
            try
            {
                File.AppendAllText(memoryFile, topic + Environment.NewLine);
            }
            catch { }
        }

        private string ReadFavoriteTopic()
        {
            if (string.IsNullOrEmpty(memoryFile) || !File.Exists(memoryFile)) return "";

            try
            {
                string[] topics = File.ReadAllLines(memoryFile);
                if (topics.Length == 0) return "";

                return topics.GroupBy(t => t).OrderByDescending(g => g.Count()).First().Key;
            }
            catch
            {
                return "";
            }
        }
    }
}