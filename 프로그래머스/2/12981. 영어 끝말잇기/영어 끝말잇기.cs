using System;
using System.Collections.Generic;
using System.Linq;

class Solution
{
    public int[] solution(int n, string[] words)
    {
        Dictionary<int, int> dicReport = new Dictionary<int, int>();
        HashSet<string> duplication = new HashSet<string>();
        int[] humans = new int[n];
        int[] answer = new int[2];

        answer[0] = 0;
        answer[1] = 0;
        int index = 0;
        char last = words[0].First();

        for (int i = 0; i < n; i++)
        {
            dicReport.Add(i, 0);
        }

        for (int turn = 0; turn < words.Length; turn++)
        {
            string w = words[turn];

            bool sign = duplication.Add(words[turn]);
            dicReport[index]++;

            //종료 조건(끝말잇기가 아니거나 겹치거나)
            if (turn != 0 && (!sign || last != w[0]))
            {
                answer[0] = index + 1;
                answer[1] = dicReport[index];
                break;
            }

            //사람은 다이얼로 돌리기
            if (index >= humans.Length - 1)
            {
                index = 0;
                last = w[w.Length - 1];
                continue;
            }

            index++;
            last = w[w.Length - 1];
        }

        return answer;
    }
}