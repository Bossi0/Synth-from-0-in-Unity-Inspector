using UnityEngine;

public class FelizCumpleanos : MonoBehaviour
{
    [SerializeField] private Synth synth;

    private void Start()
    {
        HappyBirthdaySong();
    }

    private void HappyBirthdaySong()
    {
        (Synth.Note note, int octave, float duration)[] song = new (Synth.Note, int, float)[]
        {
            // Primera linea
            (Synth.Note.Do, 4, 0.5f), (Synth.Note.Do, 4, 0.5f), (Synth.Note.Re, 4, 0.5f), (Synth.Note.Do, 4, 0.5f),
            (Synth.Note.Fa, 4, 0.5f), (Synth.Note.Mi, 4, 1.0f),

            // Segunda linea
            (Synth.Note.Do, 4, 0.5f), (Synth.Note.Do, 4, 0.5f), (Synth.Note.Re, 4, 0.5f), (Synth.Note.Do, 4, 0.5f),
            (Synth.Note.Sol, 4, 0.5f), (Synth.Note.Fa, 4, 1.0f),

            // Tercera linea
            (Synth.Note.Do, 4, 0.5f), (Synth.Note.Do, 4, 0.5f), (Synth.Note.DoAgudo, 5, 0.5f), 
            (Synth.Note.La, 4, 0.5f), (Synth.Note.Fa, 4, 0.5f), (Synth.Note.Mi, 4, 0.5f), (Synth.Note.Re, 4, 1.0f),

            // Cuarta linea
            (Synth.Note.Sib, 4, 0.5f), (Synth.Note.Sib, 4, 0.5f), (Synth.Note.La, 4, 0.5f), (Synth.Note.Fa, 4, 0.5f),
            (Synth.Note.Sol, 4, 0.5f), (Synth.Note.Fa, 4, 1.0f),
        };
        
        StartCoroutine(PlayNotes(song));
    }

    private System.Collections.IEnumerator PlayNotes((Synth.Note note, int octave, float duration)[] song)
    {
        foreach (var (note, octave, duration) in song)
        {
            if (octave == 5) synth.SetNote(GetNoteForOctave(note, octave));
            else synth.SetNote(note);

            synth.Play();               
            yield return new WaitForSeconds(duration); 
            synth.Stop();               
        }
    }

    
    private Synth.Note GetNoteForOctave(Synth.Note note, int octave) 
    {    
        if (octave == 5)
            return note;  
        return note;  
    }
}
