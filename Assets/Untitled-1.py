n = int(input("Enter a number: "))
sum = 0
for i in range(1,n+1):
    c = 0
    for j in range(1,i+1):
        if i%j == 0:
            c+=1
    if c == 2:
        sum  = sum + i
print(sum)        