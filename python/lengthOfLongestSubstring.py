class Solution:
    def lengthOfLongestSubstring(self, s: str) -> int:
        if len(s) == 0:
            return 0  # empty string

        temp = []
        max = 1

        for _, v in enumerate(s):
            if v in temp:
                t = len(temp)  # get current len
                max = t if t > max else max  # update max

                i = temp.index(v)  # get the index
                temp = temp[i + 1 :]  # slice

                temp.append(v)
            else:
                temp.append(v)
                t = len(temp)  # get current len
                max = t if t > max else max  # update max

        return max
