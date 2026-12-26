using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int solution(string[] want, int[] number, string[] discount)
    {
        Dictionary<string, int> dic = new Dictionary<string, int>();
        List<string> list = new List<string>();
        int answer = 0;
        bool flag = true;

        for (int i = 0; i < want.Length; i++)
        {
            if (!dic.ContainsKey(want[i]))
            {
                dic.Add(want[i], number[i]);
            }
            else
            {
                dic[want[i]] += number[i];
            }
        }

        for (int i = 0; i < discount.Length; i++)
        {
            list.Add(discount[i]);

            if (list.Count != 10)
            {
                continue;
            }

            flag = true;

            for (int j = 0; j < list.Count; j++)
            {
                if (!dic.ContainsKey(list[j]) || dic[list[j]] != list.Count<string>((x) => x == list[j]))
                {
                    flag = false;
                    break;
                }
            }

            if (flag)
            {
                answer++;
            }

            list.RemoveAt(0);
        }

        return answer;
    }
}
