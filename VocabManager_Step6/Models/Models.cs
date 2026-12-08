namespace VocabManager.Models;

public record Category(long Id, string Name);

public record Word(string English, string Khmer, string Pronunciation, string PartOfSpeech,
    string Example, long CategoryId, string Difficulty, string Notes);
