using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StackListQueue
{
    public class Stack_KDH<T> where T : struct
    {
        private T[] _stack;
        private int _num = 0,_max;
        public Stack_KDH(int s = 100)
        {
            if(s < 0)
            {
                s = 0;
            }
            _stack = new T[s]; // 사이즈
            _max = s-1;
        }
        public T this[int i]
        {
            get { return _stack[i]; }
        }
        public void Push(T t)
        {
            if(_num==_max)
            {
                RESIZE_KDH(_stack.Length * 2); //초과된 경우?
            }
            _stack[_num++] = t;
        }
        public T Pop()
        {
            return _stack[_num-- - 1];
        }
        private void RESIZE_KDH(int L)
        {
            T[] s = _stack;
            _stack = new T[L];
            if(_num>L)
            {
                for (int i = 0; i < L; i++)
                {
                    _stack[i] = s[i];
                }
                _num = L;
            }
            else
            {
                for (int i = 0; i < _num; i++)
                {
                    _stack[i] = s[i];
                }
            }
            _max = L-1;
        }
        public void RESIZE(int l)
        {
            RESIZE_KDH(l);
        }
        public void Clear()
        {
            _num = 0;
        }
        public bool Contains()
        {
            if(_num>0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public T Peek()
        {
            return _stack[_num-1];
        }
    }
}
