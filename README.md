# Letter to Number CLI

A sophisticated C# console application that converts text into numbers through a unique 5-step algorithmic process. This enhanced version provides an interactive CLI interface with optimized performance and comprehensive features.

## Table of Contents

- [Overview](#overview)
- [Algorithm Explanation](#algorithm-explanation)
- [Algorithm Reasoning](#algorithm-reasoning)
- [Features](#features)
- [Installation](#installation)
- [Usage](#usage)
- [Docker Support](#docker-support)
- [Examples](#examples)
- [Technical Details](#technical-details)
- [Contributing](#contributing)

## Overview

The Letter to Number CLI implements a sophisticated text-to-number conversion algorithm that processes input text through five distinct transformation steps. Each step applies specific mathematical and mapping operations to produce a final numerical sequence.

## Algorithm Explanation

The program uses a **5-Step Sequential Transformation Algorithm** that converts text into numbers through the following process:

### Step 1: Letter-to-Number Mapping
- **Process**: Each character in the input text is mapped to a corresponding number using predefined dictionaries
- **Implementation**: Two separate mappings for uppercase and lowercase letters with different value assignments
- **Example**: "Hello" → [3, 7, 4, 4, 6]

### Step 2: Alternating Sum Calculation
- **Process**: Performs alternating addition and subtraction on the number sequence
- **Pattern**: `result = n₁ + n₂ - n₃ + n₄ - n₅ + ...`
- **Example**: `3 + 7 - 4 + 4 - 6 = 4`

### Step 3: Number-to-Letter Sequence Generation
- **Process**: Converts the result into a sequence of letters using a greedy algorithm
- **Method**: Builds a sequence where digits (0-9) are added cyclically until the sum equals the target
- **Example**: Target 4 → [0, 1, 2, 1] → ['A', 'B', 'E', 'B']

### Step 4: Sequence Refinement
- **Process**: Applies the alternating sum to the letter sequence, generates a new sequence, and replaces the last 2 letters
- **Purpose**: Introduces controlled randomness and complexity
- **Example**: ['A', 'B', 'E', 'B'] → refined sequence with replaced endings

### Step 5: Final Number Generation
- **Process**: Converts refined letters back to numbers with an "even+1" rule
- **Rule**: Even numbers are incremented by 1, odd numbers remain unchanged
- **Example**: [0, 2, 4] → [1, 3, 5]

## Algorithm Reasoning

### Why This Algorithm?

1. **Deterministic Yet Complex**: The algorithm produces consistent results for the same input while creating complex transformations that are difficult to reverse-engineer.

2. **Multi-Layer Security**: The 5-step process creates multiple transformation layers, making it suitable for applications requiring obfuscated text-to-number conversion.

3. **Balanced Distribution**: The alternating sum and cyclic sequence generation help distribute output values more evenly across the number space.

4. **Performance Optimized**: 
   - **O(n)** time complexity for most operations
   - Dictionary lookups provide **O(1)** character mapping
   - LINQ operations are optimized for modern .NET runtime
   - StringBuilder usage minimizes string concatenation overhead

5. **Extensibility**: The modular design allows easy modification of mapping dictionaries or transformation rules without affecting the core algorithm structure.

### Algorithm Advantages

- **Consistency**: Same input always produces the same output
- **Complexity**: Multiple transformation steps create non-obvious relationships
- **Efficiency**: Linear time complexity with optimized data structures
- **Flexibility**: Easy to modify mappings or add new transformation steps
- **Debuggability**: Each step is clearly separated and can be traced independently

## Features

- 🚀 **High Performance**: Optimized algorithm with O(n) complexity
- 🎨 **Interactive CLI**: Colorful, user-friendly command-line interface
- 📊 **Dictionary Viewer**: Built-in tool to view character mappings
- ✅ **Input Validation**: Comprehensive error handling and validation
- 🐳 **Docker Support**: Containerized deployment ready
- 📝 **Step-by-Step Output**: Detailed process visualization
- 🔧 **Modular Design**: Easy to extend and modify

## Installation

### Prerequisites

- .NET 8.0 SDK or later
- Docker (optional, for containerized deployment)

### Local Installation

1. Clone the repository:
```bash
git clone <repository-url>
cd letter-to-number-dotnet
```

2. Build the project:
```bash
dotnet build
```

3. Run the application:
```bash
dotnet run
```

## Usage

### Interactive Mode

Run the program and follow the interactive menu:

```bash
dotnet run
```

Menu Options:
1. **Process Text to Numbers** - Convert your text through the 5-step algorithm
2. **View Dictionary Mapping** - Explore character-to-number mappings
3. **About Program** - Learn about the algorithm and features
4. **Exit** - Close the application

### Command Line Arguments

The program currently runs in interactive mode. Future versions may include direct command-line text processing.

## Docker Support

### Using Docker Compose (Recommended)

```bash
docker-compose up --build
```

### Using Docker Directly

```bash
# Build the image
docker build -t letter-to-number-cli .

# Run the container
docker run -it letter-to-number-cli
```

## Examples

### Example 1: Simple Text

**Input**: "Hello"

**Process**:
- Step 1: H(3) e(7) l(4) l(4) o(3) → [3, 7, 4, 4, 3]
- Step 2: 3 + 7 - 4 + 4 - 3 = 7
- Step 3: 7 → [0, 1, 2, 3, 1] → ['A', 'B', 'E', 'F', 'B']
- Step 4: Refinement process → ['A', 'B', 'E', 'X', 'Y']
- Step 5: Final numbers with even+1 rule → "1 3 5 X Y"

### Example 2: Mixed Case

**Input**: "Test123"

**Process**: The algorithm handles mixed case and ignores non-letter characters, processing only the alphabetic content.

## Technical Details

### Architecture

- **Language**: C# (.NET 8.0)
- **Pattern**: Modular functional design
- **Data Structures**: Dictionary-based mappings for O(1) lookups
- **Memory Management**: Efficient string handling with StringBuilder

### Performance Characteristics

- **Time Complexity**: O(n) where n is input length
- **Space Complexity**: O(n) for intermediate sequences
- **Memory Usage**: Optimized with LINQ and modern .NET features

### Key Components

1. **LetterToNumber Dictionary**: Maps characters to numbers
2. **NumberToLetter Dictionary**: Maps numbers back to characters
3. **TextToNumbers()**: Step 1 implementation
4. **AlternateSumWithSteps()**: Step 2 implementation
5. **NumberToLetters()**: Step 3 implementation
6. **RefineSequence()**: Step 4 implementation
7. **LettersToFinalNumbers()**: Step 5 implementation

## Contributing

Contributions are welcome! Please follow these guidelines:

1. Fork the repository
2. Create a feature branch
3. Make your changes with appropriate tests
4. Submit a pull request with detailed description

### Development Setup

```bash
# Clone and setup
git clone <repository-url>
cd letter-to-number-dotnet

# Install dependencies
dotnet restore

# Run tests (if available)
dotnet test

# Build
dotnet build
```

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Changelog

### Version 1.0.0
- Initial release with 5-step algorithm
- Interactive CLI interface
- Dictionary mapping viewer
- Docker support
- Comprehensive documentation