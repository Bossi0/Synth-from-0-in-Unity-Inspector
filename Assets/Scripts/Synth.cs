using UnityEngine;

public class Synth : MonoBehaviour
{
    public enum WaveForm
    {
        Sinus,
        Square,
        Triangle,
        SawTooth
    }

    public enum Note
    {
        Do,
        [InspectorName("Do#")] Reb,
        Re,
        [InspectorName("Re#")] Mib,
        Mi,
        Fa,
        [InspectorName("Fa#")] Solb,
        Sol,
        [InspectorName("Sol#")] Lab,
        La,
        [InspectorName("La#")] Sib,
        Si,
        DoAgudo,
        
    }

    private readonly float[] _frequencies = { // 4th octave
            261.6256f, 277.1826f,   // C, C#
            293.6648f, 311.1270f,   // D, D#
            329.6276f,              // E
            349.2282f, 369.9944f,   // F, F#
            391.9954f, 415.3047f,   // G, G#
            440.0000f, 466.1638f,   // A, A#
            493.8833f,              // B
            523.25f };              // C 5th octave


    private float _2PI = 0;
    private float _phase = 0;
    private int _sampleRate = 0;
    private float _increment = 0;

    [SerializeField] private WaveForm Wave = default;
    [SerializeField] private Note MusicalNote = default;
    [SerializeField, Range(3, 5)] private int Octave = 4;
    [SerializeField, Range(0, 1)] private float Volume = 0.2f;

    private void Start()
    {
        _2PI = 2 * Mathf.PI;
        _sampleRate = AudioSettings.outputSampleRate;
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        _increment = (_2PI * CalculateFrequency(MusicalNote, Octave)) / _sampleRate;

        int length = data.Length;
        for (int i = 0; i < length; i += channels)
        {
            float value = 0;

            switch (Wave)
            {
                case WaveForm.Sinus:
                    value = Volume * Mathf.Sin(_phase);
                    break;
                case WaveForm.Square:
                    value = _phase < Mathf.PI ? Volume : 0;
                    break;
                case WaveForm.Triangle:
                    float temp = (2 * Volume / Mathf.PI) * _phase;
                    value = _phase < 0 ? -Volume + temp : 3 * Volume - temp;
                    break;
                case WaveForm.SawTooth:
                    value = Volume - Volume / Mathf.PI * _phase;
                    break;
            }

            for (int j = 0; j < channels; j++)
            {
                data[i + j] = value;
            }

            _phase += _increment;
            if (_phase > _2PI) _phase -= _2PI;
        }
    }

    private float CalculateFrequency(Note note, int octave, int refereceOctave = 4) => _frequencies[(int)note] * Mathf.Pow(2, octave - refereceOctave);
    public void SetNote(Note newNote) => MusicalNote = newNote;
    public void Play()  => enabled = true; 
    public void Stop() => enabled = false; 

}
