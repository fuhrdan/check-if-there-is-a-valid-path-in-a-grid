//*****************************************************************************
//** 1391. Check if There is a Valid Path in a Grid                 leetcode **
//*****************************************************************************

class Solution {
public:
    bool hasValidPath(vector<vector<int>>& grid) {
        int m = grid.size();
        int n = grid[0].size();
        vector<vector<bool>> visited = vector<vector<bool>>(m, vector<bool>(n, false));
        
        vector<vector<vector<int>>> dirs ={
            {{0,-1}, {0,1}},
            {{-1,0}, {1,0}},
            {{0,-1}, {1,0}},
            {{0,1}, {1,0}},
            {{0,-1}, {-1,0}},
            {{-1,0}, {0,1}}
        };
        
        queue<vector<int>> q;
        
        q.push({0,0});
        
        while(!q.empty()){
            vector<int> cur = q.front(); q.pop();
            int i = cur[0], j = cur[1];
            int type = grid[i][j]-1;
            visited[i][j] = true;
            
            for(vector<int>& dir : dirs[type]){
                //next position
                int ni = i + dir[0], nj = j + dir[1];
                //not valid position or already visited
                if(ni < 0 || ni >= m || nj < 0 || nj >= n || visited[ni][nj]){
                    continue;
                }
                int ntype = grid[ni][nj]-1;
                for(vector<int>& backdir : dirs[ntype]){
                    if(ni + backdir[0] == i && nj + backdir[1] == j){
                        q.push({ni, nj});
                    }
                }
            }
        }
        
        return visited[m-1][n-1];
    }
};