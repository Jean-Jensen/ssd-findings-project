import {useEffect, useState} from "react";
import type {Finding, UserLink} from "./generated-client.ts";
import {findingClient, userLinkClient} from "./api.ts";
import {useNavigate} from "react-router-dom";

type SortKey = 'title' | 'details' | 'affectedAsset' | 'severity' | 'status' | 'users' | 'creator'

export default function FindingTablePage(){
    
    const [allFindings, setAllFindings] = useState<Finding[]>([])
    const [filtered, setFiltered] = useState<Finding[]>([])

    const [ascending, setAscending] = useState(true)
    const [loadFailed, setLoadFailed] = useState(false)
    
    const [allUsers, setAllUsers] = useState<UserLink[] | null>(null)
    const [selectedUser, setSelectedUser] = useState<string | null>(null)


    
    const [filtering, setFiltering] = useState<boolean>(false)


    useEffect(() => {
        findingClient.getAllFindings().then(result => {
            setAllFindings(result)
            setFiltered(result)
        }).catch(() => {
            setLoadFailed(true)
        })

        userLinkClient.getAllUserLinks().then((result) => {
            setAllUsers(result)
            console.log(result)
        }).catch((err ) => {
            console.log(err.message)
            setLoadFailed(true);
        })
    }, [])
    
    
    function sort(key: SortKey) {
        setAllFindings(findings => [...findings].sort((a, b) => {
            const left = a[key] ?? ''
            const right = b[key] ?? ''
            const direction = ascending ? 1 : -1
            if (left < right) return -direction
            if (left > right) return direction
            return 0
        }))
        setAscending(!ascending)
    }

    

    function filterFindings(){
        setFiltering(true);
        if(selectedUser != null && selectedUser != ""){
            let newList : Finding[] = []

            allFindings.forEach((finding) => {

                finding.users?.forEach((u) => {
                    if(u.userId == selectedUser){
                        newList = [...newList, finding];
                    }
                })

            })

            
            setFiltered(newList);
            
            console.log("filtered: ");
            console.log(filtered);
        } else {
            setFiltered(allFindings);
            console.log("filtered: " + filtered);
        }
        setFiltering(false);
    }

    if (loadFailed) return <p role="alert">Could not load findings.</p>

    if (filtering) return <p role="alert">filteringggg</p>
    
    return <div>

        <p>filter by user assigned:</p>
        {allUsers != null ?
            <div className={"sideways-div"}>
                <form >
                    <select onChange={event => setSelectedUser(event.target.value)} id={"user-select"} name="user" aria-label={`user-select`} defaultValue={""}>
                        <option value="" disabled>Select User</option>
                        <option value="" >All Users</option>
                        {allUsers!.map(u => <option value={u.userId}>{u.displayName != null ? u.displayName : u.email}</option>)}
                    </select>
                </form>

                <button onClick={() => filterFindings()}>filter</button>
            </div>
            : <></>}
        
        {filtered?.length > 0 && !filtering && (
            <div className="user-roles-table">
            <table>
                <thead>
                    <tr>
                        <th key={"title"} scope="col">Title <button onClick={() => sort("title")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"details"} scope="col">Details <button onClick={() => sort("details")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"affectedAsset"} scope="col">Affected Asset <button onClick={() => sort("affectedAsset")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"severity"} scope="col">Severity <button onClick={() => sort("severity")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"status"} scope="col">Status <button onClick={() => sort("status")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"creator"} scope="col">Creator <button onClick={() => sort("creator")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"assignedUser"} scope="col">Assigned User(s) <button onClick={() => sort("users")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"edit"} scope="col">Edit</th>


                    </tr>
                </thead>
                <TableBody records={filtered}/> 
            </table>
        </div>
        )}
    </div>
    
    
}

//rendered as child component because a change in parent state will trigger a refresh, thus allowing us to filter
function TableBody({records} : {records: Finding[]}){


    const navigate = useNavigate();

    function userListToString(users: UserLink[]){
        let finalString = ""
        let count = 0

        users.map(u => {
            count++;

            if (users.length == count){ //if this is the last one
                finalString += (u.displayName != null && u.displayName != "" ? u.displayName : u.email) ;
            } else {
                finalString += (u.displayName != null && u.displayName != "" ? u.displayName : u.email) + ", ";
            }
        })
        return finalString
    }
    
    return (
        <tbody>
        {records.map(f  => {

            return (
                <tr key={f.findingId}>
                    <td>{f.title}</td>
                    <td>{f.details}</td>
                    <td>{f.affectedAsset}</td>
                    <td>{f.severity}</td>
                    <td>{f.status}</td>
                    <td>{f.creator?.email != null ? f.creator.email : f.reporterEmail + " (external reporter)"}</td>
                    <td>{f.users != null && f.users.length > 0 ? userListToString(f.users) : "" }</td>
                    <td> <button onClick={() => {navigate(`/finding/${f.findingId}`)}}>Edit</button> </td>

                </tr>
            )
        })}
        </tbody>
    );
}