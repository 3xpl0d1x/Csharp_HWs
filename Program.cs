public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4) { }
    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _buffer = new T[cap];
        _capacity = cap;
        _size = 0;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size)
                throw new ArgumentOutOfRangeException(nameof(value), "Can't set capacity lower than Size");
            if (value != _capacity)
            {
                T[] newBuffer = new T[value];

                for (int i = 0; i < _size; i++) newBuffer[i] = _buffer[i];

                _buffer = newBuffer;
                _capacity = value;
            }
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size) throw new ArgumentOutOfRangeException(nameof(index));
            return _buffer[index];
        }
        set
        {
            if (index < 0 || index >= _size)
                throw new ArgumentOutOfRangeException(nameof(index));
            _buffer[index] = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            int newCap = _capacity == 0 ? 4 : _capacity * 2;
            Capacity = newCap;
        }
        _buffer[_size] = el;
        _size++;
    }
    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size) throw new ArgumentOutOfRangeException(nameof(idx));

        for (int i = idx; i < _size; i++) _buffer[i] = _buffer[i + 1];
        _size--;
        _buffer[_size] = default;
    }
}