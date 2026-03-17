using LLama.Common;
using LLama;
using LLama.Sampling;

namespace EBBM.LLM
{
    internal static class LLMRoot
    {
        internal static async Task start()
        {
            //string modelPath = @"C:\Users\edward.roscoe\Documents\llm\gemma-3-12b-it-Q2_K_L.gguf"; // change it to your own model path.
            string modelPath =
                @"C:\Users\edward.roscoe\Documents\llm\Qwen2.5-3B-Instruct-Q8_0.gguf"; // change it to your own model path.
            //string modelPath = @"C:\Users\edward.roscoe\Documents\llm\gemma-3-1b-it-BF16.gguf"; // change it to your own model path.

            var parameters = new ModelParams(modelPath)
            {
                ContextSize = 1024 * 32, // The longest length of chat as memory.
                GpuLayerCount = 5, // How many layers to offload to GPU. Please adjust it according to your GPU memory.
                BatchSize = 1024 * 32
            };
            using var model = LLamaWeights.LoadFromFile(parameters);
            using var context = model.CreateContext(parameters);

            var executor = new InteractiveExecutor(context);

            var chatHistory = new ChatHistory();
            chatHistory.AddMessage(AuthorRole.System
                , "");

            ChatSession session = new(executor, chatHistory);

            InferenceParams inferenceParams = new InferenceParams()
            {
                MaxTokens = 256 *
                            4,
                AntiPrompts = new List<string> { "User:" }, 
                SamplingPipeline = new DefaultSamplingPipeline()
            };

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("The chat session has started.\nUser: ");
            Console.ForegroundColor = ConsoleColor.Green;

            string userInput = Console.ReadLine();

            while (userInput != "exit")
            {
                await foreach (var text
                               in session.ChatAsync(
                                   new ChatHistory.Message(AuthorRole.User, userInput),
                                   inferenceParams))
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(text);
                }

                Console.ForegroundColor = ConsoleColor.Green;
                userInput = Console.ReadLine() ?? "";
            }
        }


        internal static async Task<string> Chat(string code)
        {
            string modelPath =
                @"C:\Users\edward.roscoe\Documents\llm\Qwen2.5-3B-Instruct-Q8_0.gguf";

            var parameters = new ModelParams(modelPath)
            {
                ContextSize = 1024 * 32, // The longest length of chat as memory.
                GpuLayerCount = 5, // How many layers to offload to GPU. Please adjust it according to your GPU memory.
                BatchSize = 1024 * 32
            };
            using var model = LLamaWeights.LoadFromFile(parameters);
            using var context = model.CreateContext(parameters);

            var executor = new InteractiveExecutor(context);

            var chatHistory = new ChatHistory();
            chatHistory.AddMessage(AuthorRole.System
                , "");

            ChatSession session = new(executor, chatHistory);

            InferenceParams inferenceParams = new InferenceParams()
            {
                MaxTokens = 256 *
                            4,
                AntiPrompts = new List<string> { "User:" },
                SamplingPipeline = new DefaultSamplingPipeline()
            };


            string response = "";
                await foreach (var text
                               in session.ChatAsync(
                                   new ChatHistory.Message(AuthorRole.User, code),
                                   inferenceParams))
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(text);
                    response += text;
                }

                return response;
        }
        }
    }

