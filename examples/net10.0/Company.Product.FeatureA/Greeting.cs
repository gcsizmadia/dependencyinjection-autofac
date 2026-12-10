// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

namespace Company.Product.FeatureA
{
    public sealed class Greeting
    {
        public Greeting(string environment, string message)
        {
            Environment = environment;
            Message = message;
        }

        public string Environment { get; }

        public string Message { get; }

        public override string ToString()
        {
            return $"Your message in the {Environment} environment is: {Message}";
        }
    }
}
