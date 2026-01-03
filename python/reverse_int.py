class Solution:
    def reverse(self, x: int) -> int:
        min_int_value = -(2**31)
        max_int_value = (2**31) - 1

        abs_value = x if x >= 0 else (x * -1)

        output = int(str(abs_value)[-1::-1])

        if x < 0:
            output *= -1

        if output < min_int_value or output > max_int_value:
            return 0
        return output
